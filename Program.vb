Imports System
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks

Module Program

    Private ReadOnly Rng As New Random()

    Private ReadOnly StatsPath As String = Path.Combine(AppContext.BaseDirectory, "stats.json")

    Private Const StartingBalance As Integer = 100
    Private Const MinBet As Integer = 1
    Private Const JackpotMultiplier As Integer = 50
    Private Const TripleMultiplier As Integer = 10
    Private Const LuckySevenMultiplier As Integer = 2

    Private Class GameStats
        Public Property Balance As Integer = StartingBalance
        Public Property TotalSpins As Integer
        Public Property Jackpots As Integer
        Public Property TripleMatches As Integer
        Public Property LuckySevens As Integer
        Public Property Losses As Integer
        Public Property CurrentDrySpell As Integer
        Public Property LongestDrySpell As Integer
        Public Property BestWin As Integer
        Public Property CurrentStreak As Integer
        Public Property BestStreak As Integer
        Public Property TopWins As List(Of Integer) = New List(Of Integer)
        Public Property LastPlayedDate As String = ""
        Public Property Achievements As List(Of String) = New List(Of String)
    End Class

    Private Class MachineSpot
        Public Property X As Integer
        Public Property Y As Integer
        Public Property Name As String
        Public Property MinBet As Integer = Program.MinBet
        Public Property JackpotMult As Integer = JackpotMultiplier
        Public Property TripleMult As Integer = TripleMultiplier
        Public Property LuckyMult As Integer = LuckySevenMultiplier
        Public Property IsHighRoller As Boolean = False
    End Class

    Private Class AchievementDef
        Public Property Key As String
        Public Property Title As String
        Public Property Description As String
    End Class

    Private ReadOnly AllAchievements As New List(Of AchievementDef) From {
        New AchievementDef With {.Key = "first_win", .Title = "First Win", .Description = "Win any payout on a spin."},
        New AchievementDef With {.Key = "triple_threat", .Title = "Triple Threat", .Description = "Match all three reels on any number."},
        New AchievementDef With {.Key = "seven_heaven", .Title = "Seven Heaven", .Description = "Hit the jackpot - three 7s."},
        New AchievementDef With {.Key = "high_roller", .Title = "High Roller", .Description = "Place a bet of 50 credits or more."},
        New AchievementDef With {.Key = "streak_master", .Title = "Streak Master", .Description = "Reach a 5-spin win streak."},
        New AchievementDef With {.Key = "vault_breaker", .Title = "Vault Breaker", .Description = "Hit the jackpot at The Vault."}
    }

    Sub Main(args As String())
        Try
            Console.Title = "Lucky 7 Casino"
        Catch
            ' Console.Title isn't supported on every platform/terminal - safe to ignore.
        End Try

        Dim stats = LoadStats()
        Dim gotDailyBonus = ApplyDailyBonus(stats)

        TryClearScreen()
        PrintTitleScreen()
        Console.WriteLine()
        If gotDailyBonus Then
            WithColor(ConsoleColor.Green, Sub() Console.WriteLine("Welcome back! Daily bonus: +20 credits."))
            Console.WriteLine()
        End If
        Console.WriteLine($"Welcome to the casino floor! Balance: {stats.Balance} credits.")
        If stats.TotalSpins > 0 Then
            Console.WriteLine($"Lifetime: {stats.TotalSpins} spins · {stats.Jackpots} jackpot(s) · {stats.LuckySevens} lucky 7s · {stats.TripleMatches} triple matches · best streak {stats.BestStreak}.")
        End If
        Console.WriteLine()
        Console.WriteLine("Use WASD or the arrow keys to walk the floor. Walk into a machine (S) to play it.")
        Console.WriteLine("Visit the Hall of Fame (H) to see your top wins. Reach the door (D), or press Q at any time, to cash out and leave.")
        Console.WriteLine()
        Console.WriteLine("Press any key to step onto the floor...")
        PauseForKey()

        Dim machines As List(Of MachineSpot) = Nothing
        Dim grid = BuildCasinoMap(machines)

        ExploreCasino(stats, grid, machines, grid.GetLength(1) \ 2, grid.GetLength(0) \ 2)

        SaveStats(stats)
        TryClearScreen()
        Console.WriteLine("Thanks for playing Lucky 7 Casino!")
        Console.WriteLine($"Final stats — spins: {stats.TotalSpins}, jackpots: {stats.Jackpots}, lucky 7s: {stats.LuckySevens}, triple matches: {stats.TripleMatches}, best streak: {stats.BestStreak}, best win: {stats.BestWin} credits.")
    End Sub

    Private Sub PrintTitleScreen()
        WithColor(ConsoleColor.Cyan, Sub()
                                         Console.WriteLine("========================================")
                                         Console.WriteLine("            LUCKY   7   CASINO")
                                         Console.WriteLine("========================================")
                                     End Sub)
    End Sub

    ' ===================== Casino floor (top-down ASCII map) =====================

    Private Function BuildCasinoMap(ByRef machines As List(Of MachineSpot)) As Char(,)
        Const width = 25
        Const height = 11

        Dim grid(height - 1, width - 1) As Char
        For y = 0 To height - 1
            For x = 0 To width - 1
                grid(y, x) = If(y = 0 OrElse y = height - 1 OrElse x = 0 OrElse x = width - 1, "#"c, "."c)
            Next
        Next
        grid(height - 1, width \ 2) = "D"c
        grid(1, width \ 2) = "H"c
        grid(height - 3, width \ 2) = "A"c

        machines = New List(Of MachineSpot) From {
            New MachineSpot With {.X = 4, .Y = 2, .Name = "Golden Sevens"},
            New MachineSpot With {.X = width - 5, .Y = 2, .Name = "Lucky Strike"},
            New MachineSpot With {.X = 4, .Y = height - 3, .Name = "Wild Reels"},
            New MachineSpot With {.X = width - 5, .Y = height - 3, .Name = "Jackpot Alley"},
            New MachineSpot With {
                .X = width \ 2, .Y = 3, .Name = "The Vault",
                .MinBet = 50, .JackpotMult = 100, .TripleMult = 20, .LuckyMult = 3,
                .IsHighRoller = True
            }
        }
        For Each m In machines
            grid(m.Y, m.X) = If(m.IsHighRoller, "R"c, "S"c)
        Next

        Return grid
    End Function

    Private Sub ExploreCasino(stats As GameStats, grid As Char(,), machines As List(Of MachineSpot), startX As Integer, startY As Integer)
        Dim px = startX
        Dim py = startY
        Dim exploring = True

        While exploring
            RenderCasino(grid, px, py, stats)
            Dim key = ReadMapKey()

            Dim dx = 0
            Dim dy = 0
            Select Case key
                Case ConsoleKey.UpArrow, ConsoleKey.W : dy = -1
                Case ConsoleKey.DownArrow, ConsoleKey.S : dy = 1
                Case ConsoleKey.LeftArrow, ConsoleKey.A : dx = -1
                Case ConsoleKey.RightArrow, ConsoleKey.D : dx = 1
                Case ConsoleKey.Q
                    exploring = False
                    Continue While
                Case Else
                    Continue While
            End Select

            Dim nx = px + dx
            Dim ny = py + dy
            If nx < 0 OrElse ny < 0 OrElse ny >= grid.GetLength(0) OrElse nx >= grid.GetLength(1) Then Continue While

            Select Case grid(ny, nx)
                Case "#"c
                    ' bump into a wall - nothing happens
                Case "S"c, "R"c
                    Dim machine = machines.First(Function(m) m.X = nx AndAlso m.Y = ny)
                    PlayMachine(stats, machine)
                Case "D"c
                    exploring = False
                Case "H"c
                    ShowHallOfFame(stats)
                Case "A"c
                    ShowAchievements(stats)
                Case Else
                    px = nx
                    py = ny
            End Select
        End While
    End Sub

    Private Sub RenderCasino(grid As Char(,), px As Integer, py As Integer, stats As GameStats)
        TryClearScreen()
        WithColor(ConsoleColor.Cyan, Sub() Console.WriteLine("=== LUCKY 7 CASINO FLOOR ==="))
        Console.WriteLine()

        Dim height = grid.GetLength(0)
        Dim width = grid.GetLength(1)
        For y = 0 To height - 1
            Dim row(width - 1) As Char
            For x = 0 To width - 1
                row(x) = If(x = px AndAlso y = py, "@"c, grid(y, x))
            Next
            PrintMapRow(row)
        Next

        Console.WriteLine()
        Console.WriteLine($"Balance: {stats.Balance} credits   Best streak: {stats.BestStreak}   Achievements: {stats.Achievements.Count}/{AllAchievements.Count}")
        Console.WriteLine("Move: WASD / arrow keys   S/R = machines (R is high-stakes)   H = Hall of Fame   A = Achievements   Q/door (D) = leave")
    End Sub

    Private Sub PrintMapRow(row As Char())
        For Each ch In row
            Dim color As ConsoleColor
            Select Case ch
                Case "#"c : color = ConsoleColor.DarkGray
                Case "S"c : color = ConsoleColor.Yellow
                Case "R"c : color = ConsoleColor.Red
                Case "D"c : color = ConsoleColor.Green
                Case "H"c : color = ConsoleColor.Magenta
                Case "A"c : color = ConsoleColor.Cyan
                Case "@"c : color = ConsoleColor.White
                Case Else : color = ConsoleColor.Gray
            End Select
            Dim c = ch
            WithColor(color, Sub() Console.Write(c))
        Next
        Console.WriteLine()
    End Sub

    Private Function ReadMapKey() As ConsoleKey
        If Console.IsInputRedirected Then
            Dim line = Console.ReadLine()
            If String.IsNullOrEmpty(line) Then Return ConsoleKey.Q
            Select Case Char.ToUpperInvariant(line(0))
                Case "W"c : Return ConsoleKey.W
                Case "A"c : Return ConsoleKey.A
                Case "S"c : Return ConsoleKey.S
                Case "D"c : Return ConsoleKey.D
                Case Else : Return ConsoleKey.Q
            End Select
        End If
        Return Console.ReadKey(True).Key
    End Function

    Private Sub ShowHallOfFame(stats As GameStats)
        TryClearScreen()
        WithColor(ConsoleColor.Magenta, Sub()
                                             Console.WriteLine(" .======================================. ")
                                             Console.WriteLine("|  " & CenterText("HALL OF FAME", 36) & "  |")
                                             Console.WriteLine(" '======================================' ")
                                         End Sub)
        Console.WriteLine()

        If stats.TopWins Is Nothing OrElse stats.TopWins.Count = 0 Then
            Console.WriteLine("No big wins yet — go make some history!")
        Else
            For i = 0 To stats.TopWins.Count - 1
                Console.WriteLine($"  {i + 1}. {stats.TopWins(i)} credits")
            Next
        End If

        Console.WriteLine()
        Console.WriteLine($"Lifetime spins: {stats.TotalSpins}   Jackpots: {stats.Jackpots}   Best streak: {stats.BestStreak}")
        Console.WriteLine()
        Console.WriteLine("Press any key to step away...")
        PauseForKey()
    End Sub

    Private Sub ShowAchievements(stats As GameStats)
        TryClearScreen()
        WithColor(ConsoleColor.Cyan, Sub()
                                          Console.WriteLine(" .======================================. ")
                                          Console.WriteLine("|  " & CenterText("ACHIEVEMENTS", 36) & "  |")
                                          Console.WriteLine(" '======================================' ")
                                      End Sub)
        Console.WriteLine()

        For Each def In AllAchievements
            Dim unlocked = stats.Achievements IsNot Nothing AndAlso stats.Achievements.Contains(def.Key)
            Dim mark = If(unlocked, "[X]", "[ ]")
            Dim line = $"{mark} {def.Title} - {def.Description}"
            WithColor(If(unlocked, ConsoleColor.Green, ConsoleColor.DarkGray), Sub() Console.WriteLine(line))
        Next

        Console.WriteLine()
        Dim total = If(stats.Achievements Is Nothing, 0, stats.Achievements.Count)
        Console.WriteLine($"{total}/{AllAchievements.Count} unlocked")
        Console.WriteLine()
        Console.WriteLine("Press any key to step away...")
        PauseForKey()
    End Sub

    Private Sub UnlockAchievement(stats As GameStats, key As String)
        If stats.Achievements Is Nothing Then stats.Achievements = New List(Of String)
        If stats.Achievements.Contains(key) Then Return

        stats.Achievements.Add(key)
        Dim def = AllAchievements.FirstOrDefault(Function(a) a.Key = key)
        If def IsNot Nothing Then
            WithColor(ConsoleColor.Magenta, Sub() Console.WriteLine($"*** Achievement unlocked: {def.Title}! ***"))
        End If
    End Sub

    Private Function ApplyDailyBonus(stats As GameStats) As Boolean
        Const bonus = 20
        Dim today = DateTime.Today.ToString("yyyy-MM-dd")

        If String.IsNullOrEmpty(stats.LastPlayedDate) Then
            stats.LastPlayedDate = today
            SaveStats(stats)
            Return False
        End If

        If stats.LastPlayedDate <> today Then
            stats.Balance += bonus
            stats.LastPlayedDate = today
            SaveStats(stats)
            Return True
        End If

        Return False
    End Function

    ' ===================== Inside a slot machine =====================

    Private Sub PlayMachine(stats As GameStats, machine As MachineSpot)
        Dim lastPayout As Integer = 0
        Dim leaving = False

        While Not leaving
            TryClearScreen()
            PrintMachineFrame(machine)
            Console.WriteLine($"Balance: {stats.Balance} credits   Win streak: {stats.CurrentStreak} (best {stats.BestStreak})")
            Console.WriteLine()

            If stats.Balance < machine.MinBet Then
                Console.WriteLine($"You need at least {machine.MinBet} credits to play here!")
                Console.Write("Reset your bankroll and keep playing? (Y/N): ")
                If ReadYesNo() Then
                    stats.Balance = StartingBalance
                    Console.WriteLine($"Bankroll reset to {StartingBalance} credits.")
                    Console.WriteLine()
                Else
                    leaving = True
                    Continue While
                End If
            End If

            Dim canGamble = lastPayout > 0
            Console.WriteLine("[SPACE] Spin    [A] Autoplay    " & If(canGamble, $"[G] Gamble {lastPayout}    ", "") & "[L] Leave machine")
            Dim choice = ReadMachineMenuKey(canGamble)

            Select Case choice
                Case " "c
                    Dim bet = AskForBet(stats.Balance, machine.MinBet)
                    Console.WriteLine()
                    Console.WriteLine("Press SPACE to pull the lever (or ENTER)...")
                    WaitForSpaceOrEnter()
                    Console.WriteLine()

                    Dim result = SpinReels(False)
                    stats.Balance -= bet
                    stats.TotalSpins += 1

                    Console.WriteLine()
                    Dim payout = ResolveOutcome(result, bet, stats, machine)
                    stats.Balance += payout
                    lastPayout = payout

                    Console.WriteLine()
                    Console.WriteLine($"Balance: {stats.Balance} credits.")
                    SaveStats(stats)
                    Console.WriteLine()
                    Console.WriteLine("Press any key to continue...")
                    PauseForKey()

                Case "A"c
                    RunAutoplay(stats, machine)
                    lastPayout = 0
                    Console.WriteLine()
                    Console.WriteLine("Press any key to continue...")
                    PauseForKey()

                Case "G"c
                    If canGamble Then
                        lastPayout = GambleDoubleOrNothing(stats, lastPayout)
                        SaveStats(stats)
                        Console.WriteLine()
                        Console.WriteLine("Press any key to continue...")
                        PauseForKey()
                    End If

                Case "L"c
                    leaving = True
            End Select
        End While
    End Sub

    Private Sub PrintMachineFrame(machine As MachineSpot)
        Dim title = "~ " & machine.Name.ToUpperInvariant() & " ~"
        WithColor(ConsoleColor.Cyan, Sub()
                                         Console.WriteLine(" .======================================. ")
                                         Console.WriteLine("|  " & CenterText(title, 36) & "  |")
                                         Console.WriteLine(" '======================================' ")
                                     End Sub)
        If machine.IsHighRoller Then
            WithColor(ConsoleColor.Red, Sub() Console.WriteLine($"High stakes: {machine.MinBet}+ credit bets, bigger payouts ({machine.JackpotMult}x / {machine.TripleMult}x / {machine.LuckyMult}x)."))
        End If
        Console.WriteLine()
    End Sub

    Private Function CenterText(text As String, width As Integer) As String
        If text.Length >= width Then Return text
        Dim totalPad = width - text.Length
        Dim left = totalPad \ 2
        Dim right = totalPad - left
        Return New String(" "c, left) & text & New String(" "c, right)
    End Function

    Private Function ReadMachineMenuKey(canGamble As Boolean) As Char
        If Console.IsInputRedirected Then
            Dim line = Console.ReadLine()
            If String.IsNullOrEmpty(line) Then Return "L"c
            Return Char.ToUpperInvariant(line(0))
        End If

        While True
            Dim key = Console.ReadKey(True).Key
            Select Case key
                Case ConsoleKey.Spacebar, ConsoleKey.Enter : Return " "c
                Case ConsoleKey.A : Return "A"c
                Case ConsoleKey.G
                    If canGamble Then Return "G"c
                Case ConsoleKey.L, ConsoleKey.Escape : Return "L"c
            End Select
        End While
        Return "L"c
    End Function

    Private Sub PauseForKey()
        If Console.IsInputRedirected Then
            Console.ReadLine()
        Else
            Console.ReadKey(True)
        End If
    End Sub

    ' ===================== Autoplay =====================

    Private Sub RunAutoplay(stats As GameStats, machine As MachineSpot)
        Console.WriteLine()
        Dim bet = AskForBet(stats.Balance, machine.MinBet)

        Console.Write("How many spins? (1-50, Enter for 10): ")
        Dim line = Console.ReadLine()
        Dim count As Integer = 10
        If Not String.IsNullOrWhiteSpace(line) Then
            Dim parsed As Integer
            If Integer.TryParse(line, parsed) Then count = Math.Max(1, Math.Min(50, parsed))
        End If

        Console.WriteLine()
        Console.WriteLine($"Autoplaying up to {count} spins at {bet} credits each.")
        Console.WriteLine("Stops early on a jackpot or if you run low on credits.")
        Thread.Sleep(500)

        Dim spinsDone = 0
        While spinsDone < count AndAlso stats.Balance >= bet
            spinsDone += 1
            Console.WriteLine()
            WithColor(ConsoleColor.DarkCyan, Sub() Console.WriteLine($"--- Autoplay spin {spinsDone}/{count} ---"))

            Dim result = SpinReels(True)
            stats.Balance -= bet
            stats.TotalSpins += 1

            Dim payout = ResolveOutcome(result, bet, stats, machine)
            stats.Balance += payout
            Console.WriteLine($"Balance: {stats.Balance} credits.")
            SaveStats(stats)

            If payout >= bet * machine.JackpotMult Then
                Console.WriteLine()
                WithColor(ConsoleColor.Magenta, Sub() Console.WriteLine("Big win! Stopping autoplay so you can enjoy it."))
                Exit While
            End If
        End While

        Console.WriteLine()
        If stats.Balance < bet Then
            Console.WriteLine("Autoplay stopped — not enough credits for another spin.")
        ElseIf spinsDone >= count Then
            Console.WriteLine($"Autoplay finished after {spinsDone} spins.")
        End If
    End Sub

    ' ===================== Double-or-nothing gamble =====================

    Private Function GambleDoubleOrNothing(stats As GameStats, currentAmount As Integer) As Integer
        Console.WriteLine()
        Console.Write($"Double or nothing on {currentAmount} credits? Calling it")
        For i = 1 To 3
            Thread.Sleep(250)
            Console.Write(".")
        Next
        Console.WriteLine()

        Dim win = Rng.Next(0, 2) = 1
        SafeBeep(If(win, 700, 180), 150)

        If win Then
            Dim newAmount = currentAmount * 2
            stats.Balance += currentAmount
            If newAmount > stats.BestWin Then stats.BestWin = newAmount
            RecordTopWin(stats, newAmount)
            WithColor(ConsoleColor.Green, Sub() Console.WriteLine($"Heads! You doubled it — now {newAmount} credits. Gamble again?"))
            Return newAmount
        Else
            stats.Balance -= currentAmount
            WithColor(ConsoleColor.DarkGray, Sub() Console.WriteLine($"Tails! You lose the {currentAmount} credits."))
            Return 0
        End If
    End Function

    ' ===================== Betting / input helpers =====================

    Private Function AskForBet(balance As Integer, minBet As Integer) As Integer
        Dim bet As Integer = 0
        Dim valid = False
        Dim suggested = Math.Min(Math.Max(minBet, 10), balance)
        While Not valid
            Console.Write($"Place your bet ({minBet}-{balance}, Enter for {suggested}): ")
            Dim input = Console.ReadLine()
            If String.IsNullOrWhiteSpace(input) Then
                bet = suggested
                valid = True
            ElseIf Integer.TryParse(input, bet) AndAlso bet >= minBet AndAlso bet <= balance Then
                valid = True
            Else
                Console.WriteLine($"Enter a number between {minBet} and {balance}.")
            End If
        End While
        Return bet
    End Function

    Private Sub WaitForSpaceOrEnter()
        If Console.IsInputRedirected Then
            Console.ReadLine()
            Return
        End If
        Dim key As ConsoleKey
        Do
            key = Console.ReadKey(True).Key
        Loop While key <> ConsoleKey.Spacebar AndAlso key <> ConsoleKey.Enter
    End Sub

    Private Function ReadYesNo() As Boolean
        If Console.IsInputRedirected Then
            Dim line = Console.ReadLine()
            Return line IsNot Nothing AndAlso line.Trim().ToUpperInvariant() = "Y"
        End If
        Dim key As ConsoleKey
        Do
            key = Console.ReadKey(True).Key
        Loop While key <> ConsoleKey.Y AndAlso key <> ConsoleKey.N
        Console.WriteLine(If(key = ConsoleKey.Y, "Y", "N"))
        Return key = ConsoleKey.Y
    End Function

    ' ===================== Reels =====================

    ''' <summary>
    ''' Spins three reels with a staggered stop (first reel locks first, then the
    ''' second, then the third) to build suspense, like a real slot machine.
    ''' Quick mode uses a short burst of frames for fast autoplay spins.
    ''' </summary>
    Private Function SpinReels(quick As Boolean) As Integer()
        Dim finalValues(2) As Integer
        For i = 0 To 2
            finalValues(i) = Rng.Next(0, 10)
        Next

        If Console.IsOutputRedirected Then
            For i = 1 To 3
                Console.Write("Spinning" & New String("."c, i))
                Console.Write(vbCr)
                Thread.Sleep(If(quick, 80, 300))
            Next
            Console.WriteLine("Spinning... done!")
            Console.WriteLine(FormatReels(finalValues(0), finalValues(1), finalValues(2)))
            Return finalValues
        End If

        Dim stopFrame() As Integer = If(quick, New Integer() {4, 6, 8}, New Integer() {16, 24, 32})
        Dim totalFrames = stopFrame(2)
        Dim current(2) As Integer
        Dim lineTop As Integer

        Try
            lineTop = Console.CursorTop
        Catch
            lineTop = -1
        End Try

        For frame = 0 To totalFrames
            If lineTop >= 0 Then
                Try
                    Console.SetCursorPosition(0, lineTop)
                Catch
                    lineTop = -1
                End Try
            End If

            For i = 0 To 2
                Dim locked = frame >= stopFrame(i)
                current(i) = If(locked, finalValues(i), Rng.Next(0, 10))
            Next

            WriteReelsLine(current(0), current(1), current(2), stopFrame, frame)

            If lineTop < 0 Then Console.Write(vbCr)

            For i = 0 To 2
                If frame = stopFrame(i) Then SafeBeep(380 - i * 60, 140)
            Next
            If frame < stopFrame(2) Then SafeBeep(500 + frame * 12, 30)

            Dim delay As Integer = If(quick, 30, 70)
            If Not quick Then
                If frame > stopFrame(0) Then delay = 90
                If frame > stopFrame(1) Then delay = 130
            End If
            Thread.Sleep(delay)
        Next

        Console.WriteLine()
        Return finalValues
    End Function

    Private Sub WriteReelsLine(a As Integer, b As Integer, c As Integer, stopFrame As Integer(), frame As Integer)
        WriteReel(a, frame >= stopFrame(0))
        Console.Write("   ")
        WriteReel(b, frame >= stopFrame(1))
        Console.Write("   ")
        WriteReel(c, frame >= stopFrame(2))
        Console.Write("   ")
    End Sub

    Private Sub WriteReel(value As Integer, locked As Boolean)
        WithColor(If(locked, ConsoleColor.Yellow, ConsoleColor.Gray), Sub()
                                                                           Console.Write("[ " & value.ToString() & " ]")
                                                                       End Sub)
    End Sub

    Private Function FormatReels(a As Integer, b As Integer, c As Integer) As String
        Return String.Format("[ {0} ]   [ {1} ]   [ {2} ]", a, b, c)
    End Function

    ' ===================== Outcome resolution =====================

    Private Function ResolveOutcome(values As Integer(), bet As Integer, stats As GameStats, machine As MachineSpot) As Integer
        Dim a = values(0)
        Dim b = values(1)
        Dim c = values(2)
        Dim payout As Integer = 0

        If bet >= 50 Then UnlockAchievement(stats, "high_roller")

        If a = 7 AndAlso b = 7 AndAlso c = 7 Then
            stats.Jackpots += 1
            stats.CurrentDrySpell = 0
            payout = bet * machine.JackpotMult
            WithColor(ConsoleColor.Magenta, Sub() Console.WriteLine($"*** JACKPOT!!! Three sevens! You win {payout} credits! ***"))
            CelebrateJackpot()
            UnlockAchievement(stats, "seven_heaven")
            If machine.IsHighRoller Then UnlockAchievement(stats, "vault_breaker")
        ElseIf a = b AndAlso b = c Then
            stats.TripleMatches += 1
            stats.CurrentDrySpell = 0
            payout = bet * machine.TripleMult
            WithColor(ConsoleColor.Green, Sub() Console.WriteLine($"You got very lucky! All three numbers match ({a}). You win {payout} credits!"))
            CelebrateTripleMatch()
            UnlockAchievement(stats, "triple_threat")
        ElseIf a = 7 OrElse b = 7 OrElse c = 7 Then
            stats.LuckySevens += 1
            stats.CurrentDrySpell = 0
            payout = bet * machine.LuckyMult
            WithColor(ConsoleColor.Yellow, Sub() Console.WriteLine($"You drew a lucky 7! You win {payout} credits."))
            SafeBeep(880, 120)
        Else
            stats.Losses += 1
            stats.CurrentDrySpell += 1
            stats.LongestDrySpell = Math.Max(stats.LongestDrySpell, stats.CurrentDrySpell)
            WithColor(ConsoleColor.DarkGray, Sub() Console.WriteLine($"No luck this time. You lose your {bet}-credit bet."))
            SafeBeep(220, 150)
        End If

        If payout > 0 Then
            stats.CurrentStreak += 1
            stats.BestStreak = Math.Max(stats.BestStreak, stats.CurrentStreak)
            If stats.CurrentStreak >= 2 Then
                WithColor(ConsoleColor.Cyan, Sub() Console.WriteLine($"Win streak: {stats.CurrentStreak} in a row!"))
            End If
            If stats.CurrentStreak >= 5 Then UnlockAchievement(stats, "streak_master")
            RecordTopWin(stats, payout)
            UnlockAchievement(stats, "first_win")
        Else
            stats.CurrentStreak = 0
        End If

        If payout > stats.BestWin Then stats.BestWin = payout
        Return payout
    End Function

    Private Sub RecordTopWin(stats As GameStats, amount As Integer)
        If stats.TopWins Is Nothing Then stats.TopWins = New List(Of Integer)
        stats.TopWins.Add(amount)
        stats.TopWins = stats.TopWins.OrderByDescending(Function(v) v).Take(5).ToList()
    End Sub

    Private Sub CelebrateJackpot()
        Console.WriteLine()
        PrintFireworks()
        Console.WriteLine()

        Dim colors() As ConsoleColor = {ConsoleColor.Red, ConsoleColor.Yellow, ConsoleColor.Green, ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.White}
        Dim text = "*** JACKPOT!!! THREE SEVENS!!! ***"
        Dim canReposition = Not Console.IsOutputRedirected
        Dim top As Integer = -1
        If canReposition Then
            Try
                top = Console.CursorTop
            Catch
                canReposition = False
            End Try
        End If

        For i = 0 To 9
            If canReposition AndAlso top >= 0 Then
                Try
                    Console.SetCursorPosition(0, top)
                Catch
                    canReposition = False
                End Try
            End If
            WithColor(colors(i Mod colors.Length), Sub() Console.Write(text))
            If Not canReposition Then Console.Write(vbCr)
            PlayFanfareNote(i)
            Thread.Sleep(90)
        Next
        Console.WriteLine()
        Console.WriteLine()
    End Sub

    Private Sub CelebrateTripleMatch()
        Dim colors() As ConsoleColor = {ConsoleColor.Green, ConsoleColor.Cyan}
        Dim canReposition = Not Console.IsOutputRedirected
        Dim top As Integer = -1
        If canReposition Then
            Try
                top = Console.CursorTop
            Catch
                canReposition = False
            End Try
        End If
        Dim text = "~ Triple match! ~"
        For i = 0 To 3
            If canReposition AndAlso top >= 0 Then
                Try
                    Console.SetCursorPosition(0, top)
                Catch
                    canReposition = False
                End Try
            End If
            WithColor(colors(i Mod colors.Length), Sub() Console.Write(text))
            If Not canReposition Then Console.Write(vbCr)
            SafeBeep(600 + i * 100, 90)
            Thread.Sleep(80)
        Next
        Console.WriteLine()
    End Sub

    Private Sub PrintFireworks()
        Dim lines() As String = {
            "         *        .        *        ",
            "     .      \  |  /      .          ",
            "        ·  )  7 7 7  (  ·           ",
            "     .      /  |  \      .          ",
            "         *        .        *        "
        }
        Dim colors() As ConsoleColor = {ConsoleColor.Yellow, ConsoleColor.Red, ConsoleColor.Magenta, ConsoleColor.Red, ConsoleColor.Yellow}
        For i = 0 To lines.Length - 1
            Dim lineIndex = i
            WithColor(colors(lineIndex), Sub() Console.WriteLine(lines(lineIndex)))
        Next
    End Sub

    Private Sub PlayFanfareNote(index As Integer)
        Dim notes() As Integer = {523, 659, 784, 1047}
        SafeBeep(notes(index Mod notes.Length), 80)
    End Sub

    Private Sub SafeBeep(frequency As Integer, durationMs As Integer)
        Try
            Task.Run(Sub()
                         Try
                             If OperatingSystem.IsWindows() Then
                                 Console.Beep(frequency, durationMs)
                             Else
                                 Console.Beep()
                             End If
                         Catch
                             ' No audio device/terminal bell available - silently skip.
                         End Try
                     End Sub)
        Catch
        End Try
    End Sub

    ' ===================== Persistence =====================

    Private Function LoadStats() As GameStats
        Try
            If File.Exists(StatsPath) Then
                Dim json = File.ReadAllText(StatsPath)
                Dim loaded = JsonSerializer.Deserialize(Of GameStats)(json)
                If loaded IsNot Nothing Then Return loaded
            End If
        Catch
            ' Corrupt or unreadable stats file - start fresh rather than crash.
        End Try
        Return New GameStats()
    End Function

    Private Sub SaveStats(stats As GameStats)
        Try
            Dim dir = Path.GetDirectoryName(StatsPath)
            If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If
            Dim json = JsonSerializer.Serialize(stats, New JsonSerializerOptions With {.WriteIndented = True})
            File.WriteAllText(StatsPath, json)
        Catch
            ' Stats are a nice-to-have; don't let a save failure interrupt the game.
        End Try
    End Sub

    Private Sub TryClearScreen()
        Try
            If Not Console.IsOutputRedirected Then Console.Clear()
        Catch
            ' Some terminals (or a non-interactive run) don't support Clear(); ignore.
        End Try
    End Sub

    ''' <summary>Runs an action with a foreground color, always restoring the previous color.</summary>
    Private Sub WithColor(color As ConsoleColor, action As Action)
        Dim previous = Console.ForegroundColor
        Console.ForegroundColor = color
        Try
            action()
        Finally
            Console.ForegroundColor = previous
        End Try
    End Sub

End Module

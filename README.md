# 🎰 Lucky 7 Casino

**Step onto the floor, find your machine, and pull the lever. The house is waiting.**

Lucky 7 Casino is a terminal-based casino game written in VB.NET. Walk around an ASCII casino floor, try four slot machines, chase the jackpot and see how long your luck holds. Your stats and bankroll are saved between runs.

📖 **New here? The [Lucky 7 Casino Wiki](https://github.com/Franxtux/Lucky7/wiki) has the full guide**: every machine, payout, achievement and more.

```
  ╔══════════════════════════╗
  ║   7  |  7  |  7          ║
  ║   J A C K P O T !        ║
  ╚══════════════════════════╝
```

---

## ✨ Features

- **Explore the casino floor:** move around a top-down ASCII casino as `@`.
- **Four named slot machines** (`S`) placed around the room:
  - Golden Sevens
  - Lucky Strike
  - Wild Reels
  - Jackpot Alley
- **Suspenseful reel spins:** the three reels stop one after another, with beep ticks that rise in pitch and a "thunk" as each reel locks.
- **Tiered payouts**, checked in this order:

  | Result | Message | Payout |
  |---|---|---|
  | `7` `7` `7` | **JACKPOT!** ASCII fireworks, a rainbow-flashing banner and a 4-note fanfare | **50× bet** |
  | Three of any other digit | *"You got very lucky!"* with a two-color flash | **10× bet** |
  | At least one `7` | *"You drew a lucky 7!"* | **2× bet** |
  | Anything else | You lose the bet | 0 |

- **Autoplay:** choose a bet and up to 50 spins. Autoplay stops early if you hit a jackpot or your balance gets low.
- **Gamble:** risk your last win on a double-or-nothing coin flip. Keep winning and you can keep going.
- **Win streaks:** the game announces your streak (*"Win streak: 3 in a row!"*) and remembers your best one.
- **Persistent stats and bankroll:** your history and credits are saved between sessions.
- **Sound with `Console.Beep`:** if there's no audio device, the game stays quiet and carries on.
- **Text-only fallback:** if input or output is redirected or piped, the game switches to a simpler text-only mode automatically.

---

## 📋 Requirements

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)

---

## 🚀 How to Run

1. Clone the repo:
   ```bash
   git clone https://github.com/Franxtux/Lucky7.git
   ```
2. Go into the project folder:
   ```bash
   cd Lucky7
   ```
3. Run it:
   ```bash
   dotnet run
   ```

You can also open the project in **Rider** or **Visual Studio** and press **Run**.

---

## 🎮 Controls

### On the casino floor

| Key | Action |
|---|---|
| `W` `A` `S` `D` / Arrow keys | Move around |
| Walk into `S` | Open that slot machine |
| Walk into `D` (door at the bottom) | Cash out and end the session |
| `Q` | Cash out and end the session (works anytime) |

### At a slot machine

| Key | Action |
|---|---|
| `SPACE` / `ENTER` | Spin (pull the lever) |
| `A` | Autoplay: pick a bet and a spin count (up to 50) |
| `G` | Gamble your last win on a double-or-nothing coin flip |
| `L` | Leave the machine |

---

## 💾 Stats & Bankroll

Your progress is saved in a `stats.json` file **next to the executable**, so it's still there next time you play. It tracks:

- Total spins
- Jackpots
- Lucky 7s
- Triple matches
- Losses
- Dry spell streak
- Best win
- Best win streak
- Current credit balance

You start with **100 credits**. If you go broke, you can reset your bankroll and start again.

---

## 📖 Want the Full Rundown?

Head over to the **[Lucky 7 Casino Wiki](https://github.com/Franxtux/Lucky7/wiki)** for everything in detail:

- [🚀 Setup](https://github.com/Franxtux/Lucky7/wiki/Setup): requirements, running the game and troubleshooting
- [🗺️ Gameplay](https://github.com/Franxtux/Lucky7/wiki/Gameplay): the casino floor, controls, Autoplay and Gamble
- [🎰 Machines](https://github.com/Franxtux/Lucky7/wiki/Machines): every machine, minimum bets and payouts
- [🏆 Progression](https://github.com/Franxtux/Lucky7/wiki/Progression): win streaks, Hall of Fame, achievements and the daily bonus
- [💾 Saving & Bankroll](https://github.com/Franxtux/Lucky7/wiki/Saving-and-Bankroll): what's saved and how bankroll resets work

---

*Good luck, and may the sevens line up for you.* 🍀
# 🎰 Lucky 7 Casino

**Step onto the floor, find your machine, and pull the lever. The house is waiting.**

Lucky 7 Casino is a terminal-based casino game written in VB.NET. Walk around an ASCII casino floor, try four slot machines, chase the jackpot and see how long your luck holds. Your stats and bankroll are saved between runs.

```
  ╔══════════════════════════╗
  ║   7  |  7  |  7          ║
  ║   J A C K P O T !        ║
  ╚══════════════════════════╝
```

---

## ✨ Features

- **Explore the casino floor:** move around a top-down ASCII casino as `@`.
- **Four named slot machines** (`S`) placed around the room:
  - Golden Sevens
  - Lucky Strike
  - Wild Reels
  - Jackpot Alley
- **Suspenseful reel spins:** the three reels stop one after another, with beep ticks that rise in pitch and a "thunk" as each reel locks.
- **Tiered payouts**, checked in this order:

  | Result | Message | Payout |
  |---|---|---|
  | `7` `7` `7` | **JACKPOT!** ASCII fireworks, a rainbow-flashing banner and a 4-note fanfare | **50× bet** |
  | Three of any other digit | *"You got very lucky!"* with a two-color flash | **10× bet** |
  | At least one `7` | *"You drew a lucky 7!"* | **2× bet** |
  | Anything else | You lose the bet | 0 |

- **Autoplay:** choose a bet and up to 50 spins. Autoplay stops early if you hit a jackpot or your balance gets low.
- **Gamble:** risk your last win on a double-or-nothing coin flip. Keep winning and you can keep going.
- **Win streaks:** the game announces your streak (*"Win streak: 3 in a row!"*) and remembers your best one.
- **Persistent stats and bankroll:** your history and credits are saved between sessions.
- **Sound with `Console.Beep`:** if there's no audio device, the game stays quiet and carries on.
- **Text-only fallback:** if input or output is redirected or piped, the game switches to a simpler text-only mode automatically.

---

## 📋 Requirements

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)

---

## 🚀 How to Run

1. Clone the repo:
   ```bash
   git clone https://github.com/Franxtux/Lucky7.git
   ```
2. Go into the project folder:
   ```bash
   cd Lucky7
   ```
3. Run it:
   ```bash
   dotnet run
   ```

You can also open the project in **Rider** or **Visual Studio** and press **Run**.

---

## 🎮 Controls

### On the casino floor

| Key | Action |
|---|---|
| `W` `A` `S` `D` / Arrow keys | Move around |
| Walk into `S` | Open that slot machine |
| Walk into `D` (door at the bottom) | Cash out and end the session |
| `Q` | Cash out and end the session (works anytime) |

### At a slot machine

| Key | Action |
|---|---|
| `SPACE` / `ENTER` | Spin (pull the lever) |
| `A` | Autoplay: pick a bet and a spin count (up to 50) |
| `G` | Gamble your last win on a double-or-nothing coin flip |
| `L` | Leave the machine |

---

## 💾 Stats & Bankroll

Your progress is saved in a `stats.json` file **next to the executable**, so it's still there next time you play. It tracks:

- Total spins
- Jackpots
- Lucky 7s
- Triple matches
- Losses
- Dry spell streak
- Best win
- Best win streak
- Current credit balance

You start with **100 credits**. If you go broke, you can reset your bankroll and start again.

---

*Good luck, and may the sevens line up for you.* 🍀

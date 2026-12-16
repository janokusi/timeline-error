# Timeline Error

Timeline Error is a short 2D desk investigation game for PC. You are an analyst at the TVA. You are ordered to prune Timeline 7749, where another version of you lives the life you always wanted. You read case documents, collect clues, avoid Miss Minutes' check-ins and decide at the terminal.

This is an unofficial, non-commercial student project inspired by Marvel's Loki.

## How to run

You need Unity 6000.6.7f1 and Git.

1. Clone the repository: `git clone <https://github.com/janokusi/timeline-error.git>`
2. In Unity Hub choose Add, then Add project from disk, and select the cloned folder.
3. Open the project. The first import takes a few minutes. If an MCP for Unity window opens, close it. The game does not need it.
4. Open `Assets/Scenes/Main.unity`.
5. Set the Game view to 16:9 and press Play.

## How to play

Controls: mouse to open documents, collect clues and use the terminal. R to restart after being caught or after an ending.

Miss Minutes repeats three phases: Away (6 s), Checking in... (1 s), WATCHING (3 s).

Suspicion goes up only while she is watching: +40 for each clue you collect and +15 per second while a classified document is open. It goes down by 4 per second while she is away or checking in. At 100 you are caught.

Choices at the terminal:

- Obey: always available. You prune the branch and lose.
- Resist: needs all 3 key clues. You win.
- Take the risk: needs at least 1 key clue. Below 50 suspicion you escape and win. At 50 or more you are caught.

When you are caught, R starts a new loop. Clues from earlier loops are crossed out in red. They show you where to look, but you must collect them again. After an ending, R restarts the whole game.

## Starting point

My own game, built from an empty Unity 2D project, not the class starter. Game briefing: 1. Clone the repository: `git clone https://github.com/janokusi/ime-projekta.git`
My own game, built from an empty Unity 2D project, not the class starter. Game briefing: "C:\Fakulteta za Dizajn, VK\Vizualne komunikacije 3. letnik\Erasmus 1st semester\Applied Artificial Intelligence\AI - Moment 1 _ Jan-Kušar.pdf"

## Agent system

Miss Minutes is a **model-based** agent, because she keeps her phase, a timer and suspicion in `MinutesState` between frames, so her decision depends on what happened before. Code: `Assets/Scripts/MissMinutesBrain.cs`.

Rule order: 1. caught stays caught, 2. the timer changes the phase, 3. suspicion rises while watching, 4. suspicion falls while away or checking in, 5. at 100 she catches you.

## The test that can fail

Run the tests in Window > General > Test Runner > EditMode > Run All. There are 21 tests and all pass.

Set `SuspicionPerClueWhileWatching` to 0 in `Assets/Scripts/Tuning.cs` and run them again. Two tests fail: `ClueWhileWatchingAddsForty` and `HighSuspicionPlusClueWhileWatchingGetsCaughtAndStaysCaught`.

## AI use

Cline wrote code from my prompts. Claude helped with prompts, code review, fixes and the English story text. Gemini made the images, and Claude cropped and resized them. I made the design decisions, pasted and corrected code by hand, and tested the game.

## Placeholders

No placeholder text or art is left in the game. Missing on purpose: sound, main menu, animation and a save system. The buttons and panels are plain coloured shapes made in code.
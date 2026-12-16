# Timeline Error (Unity)
Unofficial student project inspired by the TVA from Marvel's Loki. 2D desk investigation game, PC, mouse + keyboard.
Slice: the analyst reads case documents, collects clues, avoids Miss Minutes' check-ins, then chooses Obey, Resist or Risk at the terminal. Getting caught resets the timeline.

## Commands (Coplay MCP tools)
- Compile: read_console. 0 errors, 0 new warnings. The Input Manager deprecation warning is known: ignore it, do not change input settings.
- Test: run_tests (EditMode), then get_test_job.
- Never run Unity from the command line or dotnet.
- Play: a human presses Play.

## Files
- Assets/Scripts/Tuning.cs: every game number.
- Assets/Scripts/CaseFile.cs: documents and clues (data only).
- Assets/Scripts/Investigation.cs, MissMinutesBrain.cs: rules as plain C#, no UnityEngine types.
- Assets/Scripts/GameController.cs, DeskUI.cs, MinutesPanel.cs, TerminalPanel.cs, EndPanel.cs, DeskArt.cs: MonoBehaviours, wiring and UI only.
- Assets/Resources/Art/: AI-made sprites. Assets/Tests/EditMode/: tests.

## Rules
- All game numbers live in Assets/Scripts/Tuning.cs.
- Game rules stay in plain C# classes; MonoBehaviours only read input and draw.
- Never edit or delete a test to make it pass.
- Touch only the files named in the task. Ask before adding a package.
- Unity uses C# 9: block namespaces only.
- After every change: read_console, then the EditMode tests. Report both results.
- Same Console error twice: stop and report it.
- Never delete assets or scenes. Keep .meta files.
- Document and clue text is written by the human. Use [PLACEHOLDER] text, never invent story.
- A human commits. Do not run git commit.
- The terminal is Windows PowerShell 5.1. Run one command at a time, never use "&&". Never use Linux commands or flags such as ls -la. Use Get-ChildItem and Get-Content.
- The project path contains spaces. Use relative paths like Assets/Scripts, or put the full path in quotes.
- The project path contains spaces. Use relative paths like Assets/Scripts, or put the full path in quotes.
- Never edit .unity scene files as text. Use the Unity MCP tools or ask the human.

## Not now
No main menu, no save system, no sound, no animation, no extra levels.

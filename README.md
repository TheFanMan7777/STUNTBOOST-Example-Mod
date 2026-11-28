# STUNTBOOST example code mod

A small working mod for STUNTBOOST that shows how code mods are put together. It adds "(modded)" to the
header at the top of every room's level select. That's all it does, on purpose. Copy it, change it, and
build your own mod from it.

No game files are touched. Start the game normally and it's the same as ever. Start it with `run.bat` and
the mod is loaded.

## What you need

- STUNTBOOST installed through Steam, with Steam open.
- The [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). The game runs on .NET 8, so the mod does too.
- [ILSpy](https://github.com/icsharpcode/ILSpy), for reading the game's code.

## Running it

Double-click `run.bat`. It builds the mod, then starts the game with it loaded. Open any room and the header
ends in "(modded)".

The mod writes `HelloMod.log` in `bin\Release`. "patched" in there means everything worked.

If STUNTBOOST isn't in the default Steam folder, change the `GAMEDIR` line at the top of `run.bat`.

## What's in here

| File | What it does |
|---|---|
| `run.bat` | Builds the mod, then starts the game with it. |
| `HelloMod.csproj` | The project. Pulls in Harmony and points at the game's DLLs. |
| `StartupHook.cs` | The way in. .NET calls this before the game's code starts. |
| `Mod.cs` | The mod itself: which game method to patch, and what to change. |

## How it works

STUNTBOOST is a .NET 8 game made with MonoGame. .NET has a setting, `DOTNET_STARTUP_HOOKS`, that loads a DLL of
your choice before a program starts. `run.bat` points it at this mod.

.NET then looks inside the DLL for a class called exactly `StartupHook`, outside any namespace, and calls its
`Initialize` method. From there the mod uses [Harmony](https://harmony.pardeike.net/) to patch game methods
while the game runs. Harmony can run your code before a method (a prefix) or after it (a postfix), and can
change its arguments and its result.

[Krafs.Publicizer](https://github.com/krafs/Publicizer) lets the mod use the game's private and internal code,
which is most of it. It only works at build time and doesn't change anything in the game.

## Finding something to change

Open `STUNTBOOST.dll` from the game folder in ILSpy. The game's code is in the `SE` namespace. `GlobalGame` is
the big class that runs menus, scenes and levels, and the skater's physics live in `Player`. The UI library is
`BytingLib.dll` in the game's `libraries` folder. None of it is obfuscated, so it reads like ordinary C#.

Find the method that does what you want to change. Note its name and the names of its arguments. Harmony
matches your patch's parameters to the game's by name, so you need both.

## Patch cheat sheet

| Write this | What you get |
|---|---|
| a prefix | Runs before the method. Return `false` from a `bool` prefix and the original never runs. |
| a postfix | Runs after the method. Good for adding to whatever it built. |
| `ref string smallText` | The game's own argument, by its real name. `ref` lets you change it. |
| `GlobalGame __instance` | The object the method was called on. |
| `ref T __result` | The return value. Read it in a postfix, or replace it. |
| `ref T ___fieldName` | A private field on that object (three underscores). |

Some methods only exist under names the compiler made up, like
`<CreateLevelSelectionSceneFromChallenge>g__GetChallengePanel|...` for a function declared inside another
function. Find those by the start of the name. The numbers in them change with every game update.

The UI is a tree of BytingLib `Element`s. A postfix on the method that builds a panel can walk it and change
it with `Children`, `Parent`, `Visible`, `Insert` and `Remove`.

## Ground rules

- **Modded runs never go on the official leaderboards.** While Harmony is loaded, the game refuses to upload
  runs by itself. Leave that check alone.
- **Back up your save first.** It's in `%APPDATA%\STUNTBOOST\saves`. A mod that changes save data can break it.
- **Don't change the game's server address.** That moves your save to a different environment and sends your
  Steam login somewhere else. To change what a menu shows, patch the method that loads it.
- **Catch errors in your patches and log them.** An exception inside a patch can crash the game.
- **Expect game updates to break things.** A method gets renamed or gains an argument, and the patch stops
  matching. Look it up again in ILSpy on the new version and adjust.

## Troubleshooting

**The game doesn't open at all.** Something stopped it before its window appeared. Start it from a command
prompt with the same settings to see the error:

```
set DOTNET_STARTUP_HOOKS=<full path to bin\Release\HelloMod.dll>
set SteamAppId=2999500
cd /d "C:\Program Files (x86)\Steam\steamapps\common\STUNTBOOST"
STUNTBOOST.exe
```

**"Could not load type 'StartupHook'".** The DLL was built without `StartupHook.cs`. This happens if you build
before the file is saved, or if the class ended up inside a namespace. `run.bat` rebuilds every time, so
running it again usually fixes it.

**The game opens but nothing changes.** Look in `HelloMod.log`. No log at all means the mod never loaded, so
check the DLL path in `run.bat`. "failed" followed by an error means the patch didn't apply, which after a game
update usually means the method changed.

**The build fails with errors about events.** Make sure both `DoNotPublicize` lines are still in the project file.

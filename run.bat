@echo off
rem Builds the mod, then starts STUNTBOOST with it loaded. Steam needs to be open.
setlocal

rem Where STUNTBOOST is installed. Change it here if yours is somewhere else.
set "GAMEDIR=C:\Program Files (x86)\Steam\steamapps\common\STUNTBOOST"

rem Build every time, so the game never picks up an old copy of the mod.
dotnet build "%~dp0HelloMod.csproj" -c Release -nologo -v quiet "-p:GameDir=%GAMEDIR%"
if errorlevel 1 (
    echo The build failed, so the game wasn't started. The errors are above.
    pause
    exit /b 1
)

rem Loads the mod before the game's own code runs.
set "DOTNET_STARTUP_HOOKS=%~dp0bin\Release\HelloMod.dll"
rem Tells Steam which game this is, since it isn't being started from the Steam library.
set "SteamAppId=2999500"
rem The game has to start from its own folder or it can't find its files.
start "" /d "%GAMEDIR%" "%GAMEDIR%\STUNTBOOST.exe"

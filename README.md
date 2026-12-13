# ShinyFix

If your shinies look wrong in Crab Game (like 500% instead of 60%), this fixes it.

It happens when your PC uses a comma for decimals, like in Spain. The game reads the numbers wrong and the shiny % and glow look way too high.

## Install

1. You need **BepInEx 6 IL2CPP** (tested on build be.577).
2. Drop `ShinyFix.dll` into `Crab Game/BepInEx/plugins`.
3. Restart the game.

That's it. It's only visual, it doesn't touch your items or the server.

## How it works

On startup it tells the game to use `.` as the decimal separator, no matter what region your Windows is set to. No need to change your Windows settings.

If you want to check it loaded, look in `BepInEx/LogOutput.log` for:

```
OK: decimal separator is '.'
```

## Build

`ShinyFix.cs` is the full source. Compile it against `BepInEx.Core.dll`, `BepInEx.IL2CPP.dll`, `UnhollowerBaseLib.dll` and `BepInEx/unhollowed/Il2Cppmscorlib.dll` from your game folder.

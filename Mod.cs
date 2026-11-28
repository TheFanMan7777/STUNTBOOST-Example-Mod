using HarmonyLib;
using SE;

namespace HelloMod;

// The mod itself. Apply runs once at startup and tells Harmony which game methods to patch.
// This example adds " (modded)" to the header at the top of every room's level select.
public static class Mod
{
    public static void Apply()
    {
        try
        {
            // The ID only has to be unique to your mod. Harmony uses it to tell patches apart.
            var harmony = new Harmony("yourname.hellomod");

            // Find the game method by name (it's private, so AccessTools does the looking) and run
            // RenameRoom before it every time it's called.
            harmony.Patch(
                AccessTools.Method(typeof(GlobalGame), "CreateLevelSelectTopPanel"),
                prefix: new HarmonyMethod(typeof(Mod), nameof(RenameRoom)));
            Log("patched");
        }
        catch (Exception e)
        {
            // Usually means a game update renamed or changed the method. The game still runs, unpatched.
            Log("failed: " + e);
        }
    }

    // Runs before the game builds the level select header. Harmony matches parameters by name, and the
    // game calls this argument smallText, so taking it as ref string smallText lets us change it.
    private static void RenameRoom(ref string smallText)
    {
        smallText += " (modded)";
    }

    // Writes to HelloMod.log next to the mod's DLL (bin\Release).
    private static void Log(string text) =>
        File.AppendAllText(Path.Combine(Path.GetDirectoryName(typeof(Mod).Assembly.Location)!, "HelloMod.log"), $"{DateTime.Now:T} {text}\n");
}

using System.Runtime.CompilerServices;
using System.Runtime.Loader;

// The game loads this DLL because run.bat points DOTNET_STARTUP_HOOKS at it. .NET then looks for a
// class called exactly StartupHook, outside any namespace, and calls Initialize before the game's own
// code starts. If the class is missing, the game closes straight away, so don't rename or move it.
internal class StartupHook
{
    public static void Initialize()
    {
        string modDir = Path.GetDirectoryName(typeof(StartupHook).Assembly.Location)!;
        try
        {
            // The game doesn't know about our folder. This tells .NET to look here when it can't find
            // a DLL itself, which is how 0Harmony.dll gets loaded.
            AssemblyLoadContext.Default.Resolving += (ctx, name) =>
            {
                string dll = Path.Combine(modDir, name.Name + ".dll");
                return File.Exists(dll) ? ctx.LoadFromAssemblyPath(dll) : null;
            };
            Start();
        }
        catch (Exception e)
        {
            // An error thrown out of here closes the game. Write it down and let the game start without the mod.
            File.AppendAllText(Path.Combine(modDir, "HelloMod.log"), $"{DateTime.Now:T} startup failed: {e}\n");
        }
    }

    // A separate method so Harmony only gets loaded once the lookup above is in place.
    // NoInlining stops .NET from merging it into Initialize, which would load Harmony too early.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Start() => HelloMod.Mod.Apply();
}

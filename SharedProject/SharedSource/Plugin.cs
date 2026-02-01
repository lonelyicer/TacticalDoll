using System.Reflection;
using System.Runtime.CompilerServices;
using Barotrauma;
using HarmonyLib;

[assembly: IgnoresAccessChecksTo("Barotrauma")]
[assembly: IgnoresAccessChecksTo("DedicatedServer")]
[assembly: IgnoresAccessChecksTo("BarotraumaCore")]

namespace TacticalDoll;

public partial class Plugin : IAssemblyPlugin
{
    private Harmony? _harmony;

    public void Initialize()
    {
        _harmony = new Harmony("com.tacticaldoll.patch");
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    public void OnLoadCompleted()
    {
    }

    public void PreInitPatching()
    {
    }

    public void Dispose()
    {
        _harmony?.UnpatchSelf();
    }
}
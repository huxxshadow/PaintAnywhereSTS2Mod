using Godot;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace PaintAnywhere;

[ModInitializer(nameof(Initialize))]
public static class MainFile
{
    public const string ModId = "PaintAnywhere"; //At the moment, this is used only for the Logger and harmony names.

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        Harmony harmony = new(ModId);

        harmony.PatchAll();
        ScriptManagerBridge.LookupScriptsInAssembly(typeof(MainFile).Assembly);
        Log.Debug("Mod initialized!");
    }
}
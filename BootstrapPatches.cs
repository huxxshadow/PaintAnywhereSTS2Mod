using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace PaintAnywhere;

[HarmonyPatch]
public static class BootstrapPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(NGame), "_Ready")]
    private static void NGameReady_Postfix(NGame __instance)
    {
        foreach (var child in __instance.GetChildren())
            if (child is CombatPaintManager) return;

        __instance.AddChild(new CombatPaintManager());
        MainFile.Logger.Info("PaintAnywhere: CombatPaintManager attached.");
    }
}
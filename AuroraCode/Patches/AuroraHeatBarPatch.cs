using AuroraMod.AuroraCode.Characters;
using AuroraMod.AuroraCode.Helpers;
using AuroraMod.AuroraCode.Visuals;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.ControllerInput;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace AuroraMod.AuroraCode.Patches;

/// <summary>
/// 为战斗中的奥萝拉挂热量柱，手柄可通过角色焦点查看热量说明。
/// </summary>
[HarmonyPatch]
public static class AuroraHeatBarPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
    public static void Postfix(NCreature __instance)
    {
        try
        {
            if (__instance?.Entity?.Player?.Character is not Aurora)
            {
                return;
            }

            AuroraHeatBar.EnsureOn(__instance);
        }
        catch
        {
            // 表现层失败不得打断战斗初始化。
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(NCreature), nameof(NCreature.ShowHoverTips))]
    private static void AddHeatTipOnControllerFocus(NCreature __instance, ref IEnumerable<IHoverTip> __0)
    {
        if (NControllerManager.Instance?.InputType == InputType.Controller
            && __instance.Entity.Player?.Character is Aurora
            && __instance.Hitbox.HasFocus()
            && CombatManager.Instance.IsInProgress)
        {
            __0 = AuroraMechanicTips.Build([AuroraMechanic.Heat], __0);
        }
    }
}

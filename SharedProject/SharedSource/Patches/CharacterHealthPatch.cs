using Barotrauma;
using HarmonyLib;

// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedMember.Global
// ReSharper disable ArrangeTypeMemberModifiers
// ReSharper disable InconsistentNaming

namespace TacticalDoll.Patches;

[HarmonyPatch(typeof(CharacterHealth))]
[HarmonyPatch(nameof(CharacterHealth.UpdateDamageReductions))]
public class TacticalDollDamageReductionPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterHealth __instance, float deltaTime)
    {
        var affliction = __instance.GetAffliction("tacticaldoll");
        if (affliction == null || affliction.Strength <= 0)
            return;
        
        var healthRegen = __instance.Character.Params.Health.ConstantHealthRegeneration;
        if (!(healthRegen > 0))
            return;
        
        __instance.ReduceAfflictionOnAllLimbs("surfacetissuedamage".ToIdentifier(), healthRegen * deltaTime);
    }
}
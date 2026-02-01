using Barotrauma;
using HarmonyLib;

// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedMember.Global
// ReSharper disable ArrangeTypeMemberModifiers
// ReSharper disable InconsistentNaming

namespace TacticalDoll.Patches;

[HarmonyPatch(typeof(Character))]
[HarmonyPatch(nameof(Character.EmpVulnerability), MethodType.Getter)]
public static class CharacterPatch
{
    static void Postfix(Character __instance, ref float __result)
    {
        var affliction = __instance.CharacterHealth?.GetAffliction("tacticaldoll");
        if (affliction is { Strength: > 0 })
        {
            __result = 1f;
        }
    }
}

[HarmonyPatch(typeof(Character))]
[HarmonyPatch(nameof(Character.GiveJobItems))]
public class GiveInitialTalentPatch
{
    static void Postfix(Character __instance)
    {
        if (__instance?.Info?.Job?.Prefab?.Identifier == "tacticaldoll")
        {
            __instance.GiveTalent("tacticaldoll".ToIdentifier());
        }
    }
}

[HarmonyPatch(typeof(Character))]
[HarmonyPatch(nameof(Character.OnWearablesChanged))]
public static class NeuralCoreDebuffPatch
{
    static void Postfix(Character __instance)
    {
        var tacticalDoll = __instance.CharacterHealth?.GetAffliction("tacticaldoll");
        if (tacticalDoll == null || tacticalDoll.Strength <= 0)
            return;

        var hasNeuralCore = __instance.HasEquippedItem("neuralcore".ToIdentifier());
        
        AfflictionPrefab.Prefabs.TryGet("neuraldisconnect", out var debuffPrefab);
        if (debuffPrefab == null) return;

        if (__instance.CharacterHealth == null)
            return;
        
        var existingDebuff = __instance.CharacterHealth.GetAffliction("neuraldisconnect");

        if (!hasNeuralCore)
        {
            if (existingDebuff == null)
            {
                __instance.CharacterHealth.ApplyAffliction(null, debuffPrefab.Instantiate(50f));
            }
            else if (existingDebuff.Strength < 50f)
            {
                existingDebuff.Strength = 50f;
            }
        }
        else
        {
            if (existingDebuff != null)
            {
                existingDebuff.Strength = 0f;
            }
        }
    }
}
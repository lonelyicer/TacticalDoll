using Barotrauma;
using HarmonyLib;

// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedMember.Global
// ReSharper disable ArrangeTypeMemberModifiers
// ReSharper disable InconsistentNaming

namespace TacticalDoll.Patches;

[HarmonyPatch(typeof(CharacterInventory))]
[HarmonyPatch(nameof(CharacterInventory.PutItem))]
public static class TacticalDollGeneSplicerPatch
{
    private static readonly Identifier NeuralCoreIdentifier = "neuralcore".ToIdentifier();
    private static readonly Identifier TacticalDollAffliction = "tacticaldoll".ToIdentifier();

    public static bool Prefix(CharacterInventory __instance, Item item, int i)
    {
        if (i < 0 || i >= __instance.SlotTypes.Length)
            return true;
        
        if (__instance.SlotTypes[i] != InvSlotType.HealthInterface)
            return true;

        if (__instance.Owner is not Character character)
            return true;

        var affliction = character.CharacterHealth?.GetAffliction(TacticalDollAffliction);
        if (affliction == null || affliction.Strength <= 0)
            return true;

        return item.Prefab.Identifier == NeuralCoreIdentifier;
    }
}
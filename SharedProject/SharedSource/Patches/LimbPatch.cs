using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;
using Microsoft.Xna.Framework;

// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedMember.Global
// ReSharper disable ArrangeTypeMemberModifiers
// ReSharper disable InconsistentNaming

namespace TacticalDoll.Patches;

[HarmonyPatch(typeof(Limb))]
[HarmonyPatch(nameof(Limb.AddDamage))]
[HarmonyPatch([typeof(Vector2), typeof(IEnumerable<Affliction>), typeof(bool), typeof(float), typeof(float), typeof(Character)
])]
public static class LimbAddDamagePatch
{
    private static readonly HashSet<string> SurfaceDamageTypes =
    [
        "lacerations",
        "bitewounds",
        "blunttrauma",
        "gunshotwound"
    ];

    private static readonly HashSet<string> StructuralDamageTypes =
    [
        "organdamage",
        "explosiondamage",
        "internaldamage"
    ];

    static void Prefix(Limb __instance, ref IEnumerable<Affliction> afflictions, Character attacker)
    {
        var character = __instance.character;
        var health = character.CharacterHealth;

        var tacticalDoll = health?.GetAffliction("tacticaldoll");
        if (tacticalDoll == null || tacticalDoll.Strength <= 0)
            return;

        AfflictionPrefab.Prefabs.TryGet("surfacetissuedamage", out var surfacePrefab);
        AfflictionPrefab.Prefabs.TryGet("structuraldamage", out var structuralPrefab);
        AfflictionPrefab.Prefabs.TryGet("empdisruption", out var empDisruptionPrefab);

        var newAfflictions = new List<Affliction>();
        var hasEmpDamage = false;
        var maxEmpStrength = 0f;
        Character? empSource = null;

        foreach (var affliction in afflictions)
        {
            if (affliction.Prefab == null)
            {
                newAfflictions.Add(affliction);
                continue;
            }

            var id = affliction.Prefab.Identifier.Value.ToLowerInvariant();

            if (affliction.Prefab.AfflictionType == AfflictionPrefab.EMPType)
            {
                hasEmpDamage = true;
                if (affliction.Strength > maxEmpStrength)
                {
                    maxEmpStrength = affliction.Strength;
                    empSource = affliction.Source ?? attacker;
                }
                newAfflictions.Add(affliction);
            }
            else if (surfacePrefab != null && SurfaceDamageTypes.Contains(id))
            {
                if (health == null)
                    continue;

                var multiplier = CalculateTotalMitigation(character, __instance, affliction.Prefab);
                
                var reducedStrength = affliction.Strength * multiplier;

                if (reducedStrength > 0)
                {
                    newAfflictions.Add(surfacePrefab.Instantiate(reducedStrength, affliction.Source ?? attacker));
                }
            }
            else if (structuralPrefab != null && StructuralDamageTypes.Contains(id))
            {
                if (health == null)
                    continue;

                var multiplier = CalculateTotalMitigation(character, __instance, affliction.Prefab);
                
                var reducedStrength = affliction.Strength * multiplier;

                if (reducedStrength > 0)
                {
                    newAfflictions.Add(structuralPrefab.Instantiate(reducedStrength, affliction.Source ?? attacker));
                }
            }
            else
            {
                newAfflictions.Add(affliction);
            }
        }

        if (hasEmpDamage && empDisruptionPrefab != null)
        {
            var disruptionStrength = Math.Min(maxEmpStrength * 1.2f, 100f);
            newAfflictions.Add(empDisruptionPrefab.Instantiate(disruptionStrength, empSource));
        }

        afflictions = newAfflictions;
    }

    private static float CalculateTotalMitigation(Character character, Limb limb, AfflictionPrefab originalPrefab)
    {
        var innateResistance = character.CharacterHealth.GetResistance(originalPrefab, limb.type);
    
        var damageMultiplier = 1.0f;

        damageMultiplier *= 1.0f - innateResistance;

        if (character.Inventory == null)
            return Math.Max(0f, damageMultiplier);
        
        // ReSharper disable once LoopCanBeConvertedToQuery
        foreach (var item in character.Inventory.AllItems)
        {
            if (item == null || !character.HasEquippedItem(item))
                continue;
            
            var wearable = item.GetComponent<Wearable>();
            if (wearable == null)
                continue;

            var protectsLimb = wearable.limbType.Any(t => t == limb.type);
            if (!protectsLimb)
                continue;

            damageMultiplier = wearable.DamageModifiers.Where(damageModifier => 
                damageModifier.MatchesAffliction(originalPrefab.Identifier, originalPrefab.AfflictionType))
                .Aggregate(damageMultiplier, (current, damageModifier) => current * damageModifier.DamageMultiplier);
        }

        return Math.Max(0f, damageMultiplier);
    }
}
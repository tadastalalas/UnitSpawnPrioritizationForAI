using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using UnitSpawnPrioritizationForAI.Core;
using UnitSpawnPrioritizationForAI.Diagnostics;

namespace UnitSpawnPrioritizationForAI.Patches;

// USPFA-FEATURE: AI parties spawn their troops in the chosen order | gate: setting:EnableAISpawnPrioritization | Transpiler: vanilla hard-codes HighLevel in a local at the start of the method; only the player's party reads the game option afterwards
[HarmonyPatch(typeof(DefaultTroopSupplierProbabilityModel), nameof(DefaultTroopSupplierProbabilityModel.EnqueueTroopSpawnProbabilitiesAccordingToUnitSpawnPrioritization))]
internal static class DefaultTroopSupplierProbabilityModelPatch
{
    // Vanilla's starting value for every party except the player's.
    private const UnitSpawnPrioritizations VanillaAIMode = UnitSpawnPrioritizations.HighLevel;

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> codes = [.. instructions];
        MethodInfo getAIMode = AccessTools.Method(typeof(DefaultTroopSupplierProbabilityModelPatch), nameof(GetAIMode));

        // First statement: UnitSpawnPrioritizations local0 = UnitSpawnPrioritizations.HighLevel; -> ldc.i4.1, stloc.0
        for (int i = 0; i < codes.Count - 1; i++)
        {
            if (codes[i].opcode != OpCodes.Ldc_I4_1 || codes[i + 1].opcode != OpCodes.Stloc_0) continue;

            codes[i].opcode = OpCodes.Call;
            codes[i].operand = getAIMode;
            return codes;
        }

        UspfaLog.Warn("Transpiler target not found in DefaultTroopSupplierProbabilityModel.EnqueueTroopSpawnProbabilitiesAccordingToUnitSpawnPrioritization; AI spawn prioritization is inactive.");
        return codes;
    }

    private static UnitSpawnPrioritizations GetAIMode()
    {
        // Kept from the released version: a settings problem must never break the battle spawn.
        try
        {
            return ModSettings.EnableAISpawnPrioritization ? ModSettings.AIMode : VanillaAIMode;
        }
        catch (Exception ex)
        {
            UspfaLog.Error("Could not read the AI spawn prioritization settings. Using the vanilla order.", ex);
            return VanillaAIMode;
        }
    }
}

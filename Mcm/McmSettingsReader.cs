using TaleWorlds.Core;
using UnitSpawnPrioritizationForAI.Core;
using UnitSpawnPrioritizationForAI.Data;

namespace UnitSpawnPrioritizationForAI.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool EnableAISpawnPrioritization() => MCMSettings.Instance?.EnableAISpawnPrioritization ?? ModConfiguration.EnableAISpawnPrioritizationDefault;

    internal override UnitSpawnPrioritizations? AIMode() => MCMSettings.Instance?.AIMode?.SelectedValue?.Mode;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}

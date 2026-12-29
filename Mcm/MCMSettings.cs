using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;
using UnitSpawnPrioritizationForAI.Core;
using UnitSpawnPrioritizationForAI.Data;

namespace UnitSpawnPrioritizationForAI.Mcm;

// Compiled into UnitSpawnPrioritizationForAI.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "UnitSpawnPrioritizationForAISettings";
    private const string SaveFormat = "json2";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyBool(Texts.Ids.EnableAISpawnPrioritization, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableAISpawnPrioritizationHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableAISpawnPrioritization { get; set; } = ModConfiguration.EnableAISpawnPrioritizationDefault;

    [SettingPropertyDropdown(Texts.Ids.AIMode, Order = 1, RequireRestart = false, HintText = Texts.Ids.AIModeHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public Dropdown<AIModeOption> AIMode { get; set; } = new(AIModeOption.All, AIModeOption.IndexOf(ModConfiguration.AIModeDefault));

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 1)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}

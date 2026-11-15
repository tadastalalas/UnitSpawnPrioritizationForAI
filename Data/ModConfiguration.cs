namespace UnitSpawnPrioritizationForAI.Data;

// Shape of ModConfiguration.xml and the only place where defaults live (MCMSettings uses them too).
public class ModConfiguration
{
    public const bool EnableAISpawnPrioritizationDefault = true;
    public const string AIModeDefault = AIModeOption.HighLevelName;
    public const bool LoggingEnabledDefault = false;

    public MainSettingsSection MainSettings { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    public class MainSettingsSection
    {
        public bool EnableAISpawnPrioritization { get; set; } = EnableAISpawnPrioritizationDefault;

        // Default, HighLevel, LowLevel or Homogeneous.
        public string AIMode { get; set; } = AIModeDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}

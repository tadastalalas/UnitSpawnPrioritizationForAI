using TaleWorlds.Localization;

namespace UnitSpawnPrioritizationForAI.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=USPFA_iWwvIzc}Unit Spawn Prioritization For AI";
        public const string GroupMain = "{=USPFA_KFopm9x}Main Settings";
        public const string EnableAISpawnPrioritization = "{=USPFA_zZ2ig2Q}Enable This Modification";
        public const string EnableAISpawnPrioritizationHint = "{=USPFA_EZ68PZ3}Enable this modification. [Default: true]";
        public const string AIMode = "{=USPFA_DthTVJb}AI Spawn Prioritization Mode";
        public const string AIModeHint = "{=USPFA_f4CLFSO}Default: Based on party roster order | High Level: High tier troops spawn first | Low Level: Low tier troops spawn first | Homogeneous: Troops are spawned based on troop type instead of troop level to preserve the troop ratio on the field. [Game default: High Level]";
        public const string ModeDefault = "{=USPFA_yxl9Utu}Default";
        public const string ModeHighLevel = "{=USPFA_XcjzJIH}High Level";
        public const string ModeLowLevel = "{=USPFA_NTDjEL1}Low Level";
        public const string ModeHomogeneous = "{=USPFA_2WfW2FR}Homogeneous";
        public const string GroupTechnical = "{=USPFA_OroyHj3}Technical settings";
        public const string LoggingEnabled = "{=USPFA_QNYQ2fi}Logging for debugging";
        public const string LoggingEnabledHint = "{=USPFA_CZFjOnO}Logging for debugging (English only). [Default: disabled]";
        #endregion
    }
}

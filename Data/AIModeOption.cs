using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using UnitSpawnPrioritizationForAI.Core;

namespace UnitSpawnPrioritizationForAI.Data;

// MCM dropdown item. Public because MCM shows it through reflection (ToString).
public sealed class AIModeOption
{
    internal const string HighLevelName = nameof(UnitSpawnPrioritizations.HighLevel);

    // MCM saves the dropdown index: APPEND-ONLY, never reorder or remove entries.
    // The order is the released one: Default, High Level, Low Level, Homogeneous.
    internal static readonly AIModeOption[] All =
    [
        new(UnitSpawnPrioritizations.Default, Texts.Ids.ModeDefault),
        new(UnitSpawnPrioritizations.HighLevel, Texts.Ids.ModeHighLevel),
        new(UnitSpawnPrioritizations.LowLevel, Texts.Ids.ModeLowLevel),
        new(UnitSpawnPrioritizations.Homogeneous, Texts.Ids.ModeHomogeneous)
    ];

    private readonly TextObject _text;

    internal UnitSpawnPrioritizations Mode { get; }

    private AIModeOption(UnitSpawnPrioritizations mode, string text)
    {
        Mode = mode;
        _text = new TextObject(text);
    }

    public override string ToString() => _text.ToString();

    // Xml value: Default, HighLevel, LowLevel or Homogeneous, any case.
    internal static bool TryParse(string? value, out UnitSpawnPrioritizations mode) =>
        Enum.TryParse(value?.Trim(), true, out mode) && Enum.IsDefined(typeof(UnitSpawnPrioritizations), mode);

    internal static int IndexOf(string name)
    {
        if (!TryParse(name, out UnitSpawnPrioritizations mode))
            return 0;

        for (int i = 0; i < All.Length; i++)
        {
            if (All[i].Mode == mode)
                return i;
        }

        return 0;
    }
}

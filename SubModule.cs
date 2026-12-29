using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using UnitSpawnPrioritizationForAI.Core;

namespace UnitSpawnPrioritizationForAI;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();
        new Harmony(ModInfo.HarmonyId).PatchAll(typeof(SubModule).Assembly);
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        ModSettings.Reload();
    }
}

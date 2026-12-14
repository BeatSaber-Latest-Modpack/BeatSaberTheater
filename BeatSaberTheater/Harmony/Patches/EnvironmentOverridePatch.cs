using System;
using System.Reflection;
using HarmonyLib;
using JetBrains.Annotations;

namespace BeatSaberTheater.Harmony.Patches;

[HarmonyPatch]
[UsedImplicitly]
// ReSharper disable once InconsistentNaming
internal static class StandardLevelScenesTransitionSetupDataSOInit
{
    internal delegate void SceneTransitionDelegate(BeatmapLevel beatmapLevel, BeatmapKey beatmapKey,
        ref OverrideEnvironmentSettings overrideEnvironmentSettings);

    public static SceneTransitionDelegate? SceneTransitionCalled;

    private static MethodInfo TargetMethod()
    {
        return AccessTools.FirstMethod(typeof(StandardLevelScenesTransitionSetupData),
            m => m.Name == nameof(StandardLevelScenesTransitionSetupData.Init));
    }

    [UsedImplicitly]
    public static void Prefix(BeatmapLevel beatmapLevel, BeatmapKey beatmapKey,
        ref OverrideEnvironmentSettings overrideEnvironmentSettings)
    {
        SceneTransitionCalled?.Invoke(beatmapLevel, beatmapKey, ref overrideEnvironmentSettings);
    }
}

[HarmonyPatch]
[UsedImplicitly]
// ReSharper disable once InconsistentNaming
internal static class MissionLevelScenesTransitionSetupDataSOInit
{
    private static MethodInfo TargetMethod()
    {
        return AccessTools.FirstMethod(typeof(MissionLevelScenesTransitionSetupData),
            m => m.Name == nameof(MissionLevelScenesTransitionSetupData.Init));
    }

    [UsedImplicitly]
    private static void Prefix(BeatmapLevel beatmapLevel, BeatmapKey beatmapKey)
    {
        try
        {
            var overrideSettings = new OverrideEnvironmentSettings();
            StandardLevelScenesTransitionSetupDataSOInit.Prefix(beatmapLevel, beatmapKey, ref overrideSettings);
        }
        catch (Exception e)
        {
            Plugin._log.Warn(e);
        }
    }
}
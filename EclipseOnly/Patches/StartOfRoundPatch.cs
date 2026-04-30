using HarmonyLib;

namespace EclipseOnly.Patches;

[HarmonyPatch(typeof(StartOfRound))]
public class StartOfRoundPatch
{
    [HarmonyPatch(nameof(StartOfRound.SetPlanetsWeather))]
    [HarmonyPrefix]
    public static bool SetPlanetsWeatherPrefix(SelectableLevel[] ___levels)
    {
        foreach (SelectableLevel level in ___levels)
        {
            level.currentWeather = LevelWeatherType.Eclipsed;
        }

        return false; // Want to completely replace functionality of this method, so no need to run the original
    }
}

using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace EclipseOnly
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class EclipseOnlyBase : BaseUnityPlugin
    {
        public static ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource(MyPluginInfo.PLUGIN_GUID);

        private readonly Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        private void Awake() {
            Log.LogInfo("Eclipse Only has awoken!");

            harmony.PatchAll();
        }
    }
}

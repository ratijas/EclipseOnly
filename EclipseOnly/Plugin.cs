using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace EclipseOnly
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class EclipseOnlyBase : BaseUnityPlugin
    {
        public static ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource(MyPluginInfo.PLUGIN_GUID);
        public static EclipseOnlyBase Instance;

        private readonly Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        private void Awake() {
            if (Instance is null) {
                Instance = this;
            }

            Log.LogInfo("Eclipse Only has awoken!");

            harmony.PatchAll();
        }
    }
}

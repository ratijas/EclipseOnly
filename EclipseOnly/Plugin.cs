using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace EclipseOnly
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class EclipseOnlyBase : BaseUnityPlugin
    {
        public static new ManualLogSource Logger { get; private set; } = null!;

        private readonly Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        private void Awake() {
            Logger = base.Logger;
            Logger.LogInfo("Eclipse Only has awoken!");

            harmony.PatchAll();
        }
    }
}

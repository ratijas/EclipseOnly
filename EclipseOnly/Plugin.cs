using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace EclipseOnly
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class EclipseOnlyBase : BaseUnityPlugin
    {
        public static new ManualLogSource Logger { get; private set; } = null!;

        private void Awake() {
            Logger = base.Logger;
            Logger.LogInfo("Eclipse Only has awoken!");

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), MyPluginInfo.PLUGIN_GUID);
        }
    }
}

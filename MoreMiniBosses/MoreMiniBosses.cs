using BepInEx;
using Jotunn;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;

namespace JotunnModStub
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    internal class FeruxModTemplate : BaseUnityPlugin
    {
        public const string PluginGUID = "com.feruxiuvenis.more_mini_bosses";
        public const string PluginName = "MoreMiniBosses";
        public const string PluginVersion = "0.0.1";
        
        public static CustomLocalization Localization = LocalizationManager.Instance.GetLocalization();

        private void Awake()
        {
            Logger.LogInfo("MoreMiniBosses: Awake called");

            PrefabManager.OnVanillaPrefabsAvailable += AddItems;
        }

        void AddItems()
        {
            Logger.LogInfo("MoreMiniBosses: AddItems called");

            PrefabManager.OnVanillaPrefabsAvailable -= AddItems;
        }
    }
}
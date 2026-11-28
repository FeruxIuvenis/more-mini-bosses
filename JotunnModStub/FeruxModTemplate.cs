using BepInEx;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;

namespace JotunnModStub
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    internal class FeruxModTemplate : BaseUnityPlugin
    {
        public const string PluginGUID = "com.feruxiuvenis.feruxmodtemplate";
        public const string PluginName = "FeruxModTemplate";
        public const string PluginVersion = "1.0.0";
        
        public static CustomLocalization Localization = LocalizationManager.Instance.GetLocalization();

        private void Awake()
        {
            Logger.LogInfo("FeruxModTemplate: Awake called");

            PrefabManager.OnVanillaPrefabsAvailable += AddItems;
        }

        void AddItems()
        {
            Logger.LogInfo("FeruxModTemplate: AddItems called");

            PrefabManager.OnVanillaPrefabsAvailable -= AddItems;
        }
    }
}
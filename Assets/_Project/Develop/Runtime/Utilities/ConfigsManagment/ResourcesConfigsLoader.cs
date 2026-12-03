using Assets._Project.Develop.Runtime.Configs.Gameplay.Abilities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Buttons;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Meta.Abilities;
using Assets._Project.Develop.Runtime.Configs.Meta.AbilitiesUpgradeShop;
using Assets._Project.Develop.Runtime.Configs.Meta.PlayerStatistics;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.Utilites.AssetsManagment;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utilites.ConfigsManagment
{
    public class ResourcesConfigsLoader : IConfigsLoader
    {
        private readonly ResourcesAssetsLoader _resources;
        private readonly Dictionary<Type, string> _configResourcesPath = new()
        {
            { typeof(LevelListConfig),"Configs/Gameplay/Levels/LevelListConfig"},
            { typeof(StartWalletConfig),"Configs/StartWalletConfig"},
            { typeof(WalletSettingsConfig),"Configs/WalletSettingsConfig"},
            { typeof(PlayerStatisticsStartConfig),"Configs/PlayerStatisticsStartConfig"},
            { typeof(CurrencyIconsConfig),"Configs/CurrencyIconsConfig"},
            { typeof(AbilitySelectButtonConfig),"Configs/Gameplay/UI/AbilitySelectButtonConfig"},
            { typeof(ActiveAbilitiesConfigsContainer),"Configs/Abilities/ActiveAbilities/ActiveAbilitiesConfigsContainer"},
            { typeof(PlayerAbilitiesUpgradeConfig),"Configs/Meta/Abilities/PlayerAbilitiesUpgradeConfig"},
            { typeof(UpgradeAbilitiesViewConfig),"Configs/Meta/Abilities/UpgradeAbilitiesViewConfig"},
            { typeof(PurchaseButtonConfig),"Configs/Meta/Abilities/PurchaseButtonConfig"}
        };

        public ResourcesConfigsLoader(ResourcesAssetsLoader resources)
        {
            _resources = resources;
        }

        public IEnumerator LoadAsync(Action<Dictionary<Type, object>> onConfigsLoaded)
        {
            Dictionary<Type, object> loadedConfigs = new();
            foreach (KeyValuePair<Type, string> configResourcesPath in _configResourcesPath)
            {
                ScriptableObject config = _resources.Load<ScriptableObject>(configResourcesPath.Value);
                loadedConfigs.Add(configResourcesPath.Key, config);
                yield return null;
            }

            onConfigsLoaded?.Invoke(loadedConfigs);
        }
    }
}
using Assets._Project.Develop.Runtime.Configs.Meta.PlayerStatistics;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilites.ConfigsManagment;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders
{
    public class PlayerDataProvider : DataProvider<PlayerData>
    {
        private readonly ConfigsProviderService _configsProviderService;
        public PlayerDataProvider(
            ISaveLoadService saveLoadService,
            ConfigsProviderService configsProviderService) : base(saveLoadService)
        {
            _configsProviderService = configsProviderService;
        }

        protected override PlayerData GetOriginData()
        {
            PlayerStatisticsStartConfig playerStatisticsConfig = _configsProviderService.GetConfig<PlayerStatisticsStartConfig>();

            return new PlayerData()
            {
                WalletData = InitWalletData(),
                WinsCountData = playerStatisticsConfig.WinsCount,
                DefeatCountData = playerStatisticsConfig.DefeatsCount,
                AbilitiesUpgradeLevel = InitAbilityUpgradesLevels()
            };
        }

        private Dictionary<AbilityTypes,int> InitAbilityUpgradesLevels()
        {
            Dictionary<AbilityTypes, int> abilityUpgradesLevels = new();

            foreach (AbilityTypes type in Enum.GetValues(typeof(AbilityTypes)))
                abilityUpgradesLevels.Add(type, 0);

            return abilityUpgradesLevels;
        }

        private Dictionary<CurrencyTypes, int> InitWalletData()
        {
            Dictionary<CurrencyTypes, int> walletData = new();

            StartWalletConfig walletConfig = _configsProviderService.GetConfig<StartWalletConfig>();
            walletData.Add(CurrencyTypes.Gold,walletConfig.WalletGoldBalance);
            walletData.Add(CurrencyTypes.Diamonds,walletConfig.WalletDiamondsBalance);

            return walletData;
        }
    }
}
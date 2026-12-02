using Assets._Project.Develop.Runtime.Configs.Meta.Abilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilites.ConfigsManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System.Collections.Generic;
using System.Linq;

namespace Assets._Project.Develop.Runtime.Meta.Features.UpgaradeAbilities
{
    public class UpgrageAbilitiesService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private ConfigsProviderService _configProviderService;

        private Dictionary<AbilityTypes, ReactiveVariable<int>> _abilityLevels = new();

        public UpgrageAbilitiesService(PlayerDataProvider playerDataProvider,ConfigsProviderService configProviderService)
        {
            _configProviderService = configProviderService;

            playerDataProvider.RegisterReader(this);
            playerDataProvider.RegisterWriter(this);
        }

        public List<AbilityTypes> AvailableAbilities => _abilityLevels.Keys.ToList();

        public IReadonlyVariable<int> GetAbilityLevelFor(AbilityTypes abilityType)
            => _abilityLevels[abilityType];

        private PlayerStatsUpgradeConfig PlayerStatsByLevelConfig => _configProviderService.GetConfig<PlayerStatsUpgradeConfig>();

        public float GetCurrentStatValueFor(AbilityTypes ability)
        {
            return PlayerStatsByLevelConfig.GetStatConfig(ability).StatValues[_abilityLevels[ability].Value-1];
        }

        public CurrencyTypes GetUpgradeCostTypeFor(AbilityTypes type)
        {
            return PlayerStatsByLevelConfig.GetStatConfig(type).CostType;
        }

        public bool TryGetStatValueForNextLevel(AbilityTypes ability, out float statValue)
        {
            StatUpgradeCostConfig statData = PlayerStatsByLevelConfig.GetStatConfig(ability);

            if(statData.StatValues.Count<= _abilityLevels[ability].Value)
            {
                statValue = 0;
                return false;
            }
            statValue = statData.StatValues[_abilityLevels[ability].Value];
            return true;
        }

        public bool TryGetUpgradeCostFor(AbilityTypes ability, out CurrencyTypes currency,out int cost)
        {
            StatUpgradeCostConfig statData = PlayerStatsByLevelConfig.GetStatConfig(ability);

            if(statData.UpgradeToNextLevelCost.Count <= _abilityLevels[ability].Value-1)
            {
                currency = default(CurrencyTypes);
                cost = 0;
                return false;
            }

            currency = statData.CostType;
            cost = statData.UpgradeToNextLevelCost[_abilityLevels[ability].Value-1];
            return true;
        }

        public bool TryUpgradeAbility(AbilityTypes ability)
        {
            StatUpgradeCostConfig statData = PlayerStatsByLevelConfig.GetStatConfig(ability);

            if(statData.StatValues.Count <= _abilityLevels[ability].Value)
                return false;

            _abilityLevels[ability].Value += 1;
            return true;
        }

        public void ReadFrom(PlayerData data)
        {
            foreach (var abilityLevel in data.AbilitiesUpgradeLevel)
            {
                if(_abilityLevels.ContainsKey(abilityLevel.Key))
                    _abilityLevels.Add(abilityLevel.Key,new ReactiveVariable<int> (abilityLevel.Value));
                else 
                    _abilityLevels.Add(abilityLevel.Key, new ReactiveVariable<int> (abilityLevel.Value));
            }
        }

        public void WriteTo(PlayerData data)
        {
            foreach (var ability in _abilityLevels)
            {
                if(data.AbilitiesUpgradeLevel.ContainsKey(ability.Key))
                    data.AbilitiesUpgradeLevel[ability.Key] = ability.Value.Value;
                else
                    data.AbilitiesUpgradeLevel.Add(ability.Key,ability.Value.Value);
            }
        }
    }
}
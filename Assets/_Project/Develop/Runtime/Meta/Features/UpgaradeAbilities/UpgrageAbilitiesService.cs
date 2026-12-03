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

        private PlayerAbilitiesUpgradeConfig PlayerAbilitiesByLevelConfig => _configProviderService.GetConfig<PlayerAbilitiesUpgradeConfig>();

        public float GetCurrentAbilityValueFor(AbilityTypes ability)
        {
            return PlayerAbilitiesByLevelConfig.GetAbilityConfig(ability).AbilityStatValues[_abilityLevels[ability].Value-1];
        }

        public CurrencyTypes GetUpgradeCostTypeFor(AbilityTypes type)
        {
            return PlayerAbilitiesByLevelConfig.GetAbilityConfig(type).CostType;
        }

        public bool TryGetAbilityValueForNextLevel(AbilityTypes ability, out float abilityValue)
        {
            AbilityUpgradeCostConfig abilityData = PlayerAbilitiesByLevelConfig.GetAbilityConfig(ability);

            if(abilityData.AbilityStatValues.Count<= _abilityLevels[ability].Value)
            {
                abilityValue = 0;
                return false;
            }
            abilityValue = abilityData.AbilityStatValues[_abilityLevels[ability].Value];
            return true;
        }

        public bool TryGetUpgradeCostFor(AbilityTypes ability, out CurrencyTypes currency,out int cost)
        {
            AbilityUpgradeCostConfig abilityData = PlayerAbilitiesByLevelConfig.GetAbilityConfig(ability);

            if(abilityData.UpgradeToNextLevelCost.Count <= _abilityLevels[ability].Value)
            {
                currency = default(CurrencyTypes);
                cost = 0;
                return false;
            }

            currency = abilityData.CostType;
            cost = abilityData.UpgradeToNextLevelCost[_abilityLevels[ability].Value];
            return true;
        }

        public bool TryUpgradeAbility(AbilityTypes ability)
        {
            AbilityUpgradeCostConfig abilityData = PlayerAbilitiesByLevelConfig.GetAbilityConfig(ability);

            if(abilityData.AbilityStatValues.Count <= _abilityLevels[ability].Value)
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
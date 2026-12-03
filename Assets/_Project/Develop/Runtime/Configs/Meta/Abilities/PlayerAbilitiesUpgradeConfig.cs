using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.Abilities
{
    [CreateAssetMenu(menuName = "Configs/Meta/PlayerAbilitiesUpgradeConfig", fileName = "PlayerAbilitiesUpgradeConfig")]
    public class PlayerAbilitiesUpgradeConfig : ScriptableObject
    {
        [SerializeField] private List<AbilityUpgradeCostConfig> _abilities = new List<AbilityUpgradeCostConfig>();

        public AbilityUpgradeCostConfig GetAbilityConfig(AbilityTypes type)
            => _abilities.First(s => s.Type == type);
    }

    [Serializable]
    public class AbilityUpgradeCostConfig
    {
        [field: SerializeField] public AbilityTypes Type { get; private set; }
        [field: SerializeField] public List<float> AbilityStatValues { get; private set; }
        [field: SerializeField] public CurrencyTypes CostType { get; private set; }
        [field: SerializeField] public List<int> UpgradeToNextLevelCost { get; private set; }
    }
}
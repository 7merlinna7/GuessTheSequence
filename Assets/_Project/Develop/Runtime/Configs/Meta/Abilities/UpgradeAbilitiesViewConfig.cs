using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.Abilities
{
    [CreateAssetMenu(menuName = "Configs/Meta/UpgradeAbilitiesViewConfig", fileName = "UpgradeAbilitiesViewConfig")]
    public class UpgradeAbilitiesViewConfig : ScriptableObject
    {
        [SerializeField] private List<AbilityViewConfig> _abilitiesShowDatas = new List<AbilityViewConfig>();

        public IReadOnlyList<AbilityViewConfig> AbilitiesShowDatas => _abilitiesShowDatas;

        public AbilityViewConfig GetStatViewData(AbilityTypes type) => _abilitiesShowDatas.First(s => s.Type == type);
    }

    [Serializable]
    public class AbilityViewConfig
    {
        [field: SerializeField] public AbilityTypes Type { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Sprite Sprite { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
    }
}
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.Abilities
{
    [CreateAssetMenu(menuName = "Configs/Meta/StatsViewConfig", fileName = "StatsViewConfig")]
    public class StatsViewConfig : ScriptableObject
    {
        [SerializeField] private List<StatViewConfig> _statsShowDatas = new List<StatViewConfig>();

        public IReadOnlyList<StatViewConfig> StatsShowDatas => _statsShowDatas;

        public StatViewConfig GetStatViewData(AbilityTypes type) => _statsShowDatas.First(s => s.Type == type);
    }

    [Serializable]
    public class StatViewConfig
    {
        [field: SerializeField] public AbilityTypes Type { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Sprite Sprite { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
    }
}
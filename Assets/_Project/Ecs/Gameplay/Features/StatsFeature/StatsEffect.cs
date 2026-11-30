using System;
using System.Collections.Generic;

namespace Assets._Project.Ecs.Gameplay.Features.StatsFeature
{
    public class StatsEffect : IStatsEffect
    {
        private AbilityTypes _statType;
        private Func<float, float> _applyEffect;

        public StatsEffect(AbilityTypes statType, Func<float, float> applyEffect)
        {
            _statType = statType;
            _applyEffect = applyEffect;
        }

        public void ApplyTo(Dictionary<AbilityTypes, float> stats)
        {
            stats[_statType] = _applyEffect(stats[_statType]);
        }

    }
}
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature.Abilities;
using Assets._Project.Ecs.Gameplay.Features.ExplotionFeatures;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System.Collections.Generic;

namespace Assets._Project.Ecs.Gameplay.Features.Player
{
    public class PlayerFactory
    {

        public Entity CreatePlayer()
        { 
            Entity entity = new Entity();

            Dictionary<AbilityTypes, float> baseStats = new()
            {
                {AbilityTypes.Damage, 50},
            };
            Dictionary<AbilityTypes, float> modifiedStatsStats = new(baseStats);

            StatsEffectsList statsEffectsList = new StatsEffectsList();
            statsEffectsList.Add(new StatsEffect(AbilityTypes.Damage, stat => stat * (1.0f + 0.2f)));

            entity
                .AddExplotionDamage(new ReactiveVariable<float>(50))

                .AddStatEffects(statsEffectsList)
                .AddBaseStats(baseStats)
                .AddModifiedStats(modifiedStatsStats)
                .AddAbilities()

                //regenerationAbility
                .AddCurrentTarget()
                .AddTargetRegenerationInitialTime(new ReactiveVariable<float>(1))
                .AddTargetRegenerationCurrentTime()
                .AddTargetRegenerationСoefficient(new ReactiveVariable<float>(0.05f))
                .AddSystem(new TargetRegenerationSystem())

                .AddSystem(new AbilityOnAddActivatorSystem())
                .AddSystem(new DamageStatSynchronizerSystem())
                .AddSystem(new StatsEffectsApplierSystem());


            return  entity;
        }


    }
}
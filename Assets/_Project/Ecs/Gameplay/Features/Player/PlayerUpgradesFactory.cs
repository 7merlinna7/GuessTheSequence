using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.UpgaradeAbilities;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature.Abilities;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using Assets._Project.Ecs.Gameplay.Features.TowerFeature;
using System;
using System.Collections.Generic;

namespace Assets._Project.Ecs.Gameplay.Features.Player
{
    public class PlayerUpgradesFactory 
    {
        private DIContainer _container;
        private readonly UpgrageAbilitiesService _upgrageAbilitiesService;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private TowerHolderService _towerHolderService;

        public PlayerUpgradesFactory(DIContainer container)
        {
            _container = container;
            _upgrageAbilitiesService = _container.Resolve<UpgrageAbilitiesService>();
            _entitiesLifeContext = _container.Resolve<EntitiesLifeContext>();
            _towerHolderService = _container.Resolve<TowerHolderService>();
        }

        public void CreatePassiveAbilitiesFor(Entity player)
        {
            foreach (AbilityTypes abilityType in Enum.GetValues(typeof(AbilityTypes)))
            {
                if (_upgrageAbilitiesService.GetAbilityLevelFor(abilityType).Value > 0)
                    CreateAbilityFor(player, abilityType);
            }
        }

        private void CreateAbilityFor(Entity entity,AbilityTypes ability)
        {
            switch (ability)
            {
                case AbilityTypes.Damage:
                    CreateUpgradeDamageAbility(entity,AbilityTypes.Damage);
                    break;

                case AbilityTypes.Regeneration:
                    CreateTargetRegenerationAbility(entity, AbilityTypes.Regeneration);
                    break;

                case AbilityTypes.DestroyEnemies:
                    CreateDealDamageToEnemiesAbility(entity, AbilityTypes.DestroyEnemies);
                    break;

                default:
                    throw new ArgumentException();
            }
        }

        private void CreateUpgradeDamageAbility(Entity player, AbilityTypes ability)
        {
            Dictionary<AbilityTypes, float> baseStats = new()
            {
                {ability, player.ExplotionDamage.Value},
            };
            Dictionary<AbilityTypes, float> modifiedStatsStats = new(baseStats);

            StatsEffectsList statsEffectsList = new StatsEffectsList();

            float value = _upgrageAbilitiesService.GetCurrentAbilityValueFor(ability);

            statsEffectsList.Add(new StatsEffect(AbilityTypes.Damage, stat => stat * (1.0f + value)));

            player
                .AddStatEffects(statsEffectsList)
                .AddBaseStats(baseStats)
                .AddModifiedStats(modifiedStatsStats)
                .AddAbilities()
                .AddSystem(new AbilityOnAddActivatorSystem())
                .AddSystem(new DamageStatSynchronizerSystem())
                .AddSystem(new StatsEffectsApplierSystem());
        }

        private void CreateTargetRegenerationAbility(Entity player, AbilityTypes ability)
        {
            float value = _upgrageAbilitiesService.GetCurrentAbilityValueFor(ability);

            player
                .AddCurrentTarget(new ReactiveVariable<Entity>(_towerHolderService.Tower))
                .AddTargetRegenerationInitialTime(new ReactiveVariable<float>(1))
                .AddTargetRegenerationCurrentTime()
                .AddTargetRegenerationСoefficient(new ReactiveVariable<float>(value))
                .AddTargetRegenerationIsActive(new ReactiveVariable<bool>(true))
                .AddSystem(new TargetRegenerationSystem());
        }

        private void CreateDealDamageToEnemiesAbility(Entity player, AbilityTypes ability)
        {
            float value = _upgrageAbilitiesService.GetCurrentAbilityValueFor(ability);

            player
                .AddDamageToEnemies(new ReactiveVariable<float>(50))
                .AddDealDamageToEnemiesIsActive(new ReactiveVariable<bool>(true))
                .AddResetAbilityEvent()
                .AddEnemiesCountToDamage(new ReactiveVariable<int>((int)value))
                .AddSystem(new DealDamageToEnemiesSystem(_entitiesLifeContext));
        }
    }
}
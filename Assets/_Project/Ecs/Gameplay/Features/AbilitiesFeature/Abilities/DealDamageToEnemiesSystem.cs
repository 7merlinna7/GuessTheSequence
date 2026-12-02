using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.EntitiesCore.Systems;
using Assets._Project.Ecs.Gameplay.Features.TeamsFeature;
using Assets._Project.Ecs.Utilities.Conditions;
using System;
using System.Collections.Generic;

namespace Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature.Abilities
{
    public class DealDamageToEnemiesSystem : IInitializableSystem,IUpdatableSystem,IDisposableSystem
    {
        private readonly EntitiesLifeContext _lifeContext;

        public DealDamageToEnemiesSystem(EntitiesLifeContext lifeContext)
        {
            _lifeContext = lifeContext;
        }

        private ReactiveVariable<Teams> _sourceTeam;
        private Entity _player;

        private List<Entity> _filtredEnemies;

        private ReactiveVariable<int> _enemiesCount;
        private int _enemiesToDamage;
        private ReactiveVariable<float> _damage;

        private ReactiveEvent _resetAbility;
        IDisposable _resetAbilityDisposable;
        private ReactiveVariable<bool> _isActive;

        public void OnInit(Entity entity)
        {
            _player = entity;
            _sourceTeam = entity.Team;
            _enemiesCount = entity.EnemiesCountToDamage;
            _damage = entity.DamageToEnemies;
            _resetAbility = entity.ResetAbilityEvent;
            _isActive = entity.DealDamageToEnemiesIsActive;


            _isActive.Value = true;
            _enemiesToDamage = _enemiesCount.Value;
            _resetAbilityDisposable =_resetAbility.Subscribe(OnAbilityReset);
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isActive.Value == false)
                return;

            if(_enemiesCount.Value == 0)
                _isActive.Value = false;

            FilterEnemies();
            DealDamageToEnemies();
        }

        public void OnDispose()
        {
            _resetAbilityDisposable?.Dispose();
        }

        private void OnAbilityReset()
        {
            _isActive.Value = true;
            _enemiesToDamage = _enemiesCount.Value;
        }

        private void FilterEnemies()
        {
            List<Entity> entitiesList = new List<Entity>(_lifeContext.Entities);
            _filtredEnemies = new();

            foreach (Entity entity in entitiesList)
            {
                ICompositeCondition enemyCanApplayDamage;
                entity.TryGetCanApplayDamage(out enemyCanApplayDamage);

                if (enemyCanApplayDamage == null)
                    continue;

                if (enemyCanApplayDamage.Evaluate() && entity.Team.Value != _sourceTeam.Value)
                    _filtredEnemies.Add(entity);
            }
        }

        private void DealDamageToEnemies()
        {
            if (_filtredEnemies.Count >= _enemiesToDamage)
            {
                for (int i = 0; i < _enemiesToDamage; i++)
                {
                    Entity enemy = _filtredEnemies[i];
                    EntitiesHelper.TryTakeDamageFrom(_player, enemy, _damage.Value);
                }

                _enemiesToDamage = 0;
            }
            else
            {
                foreach (Entity enemy in _filtredEnemies)
                {
                    EntitiesHelper.TryTakeDamageFrom(_player, enemy, _damage.Value);
                    _enemiesToDamage--;
                }
            }
        }
    }
}
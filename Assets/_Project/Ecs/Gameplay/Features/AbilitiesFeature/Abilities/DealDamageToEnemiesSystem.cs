using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.EntitiesCore.Systems;
using Assets._Project.Ecs.Gameplay.Features.AplyDamage;
using Assets._Project.Ecs.Gameplay.Features.TeamsFeature;
using Assets._Project.Ecs.Utilities.Conditions;
using System.Collections.Generic;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEngine.EventSystems.EventTrigger;

namespace Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature.Abilities
{
    public class DealDamageToEnemiesSystem : IInitializableSystem,IUpdatableSystem
    {
        private readonly EntitiesLifeContext _lifeContext;
        private ReactiveVariable<Teams> _sourceTeam;
        private Entity _player;

        private List<Entity> _filtredEnemies;

        private ReactiveVariable<int> _enemiesCount;
        private ReactiveVariable<float> _damage;

        private ReactiveVariable<float> _initialTime;
        private ReactiveVariable<float> _currentTime;

        public void OnInit(Entity entity)
        {
            _currentTime.Value = 0;
        }

        public void OnUpdate(float deltaTime)
        {
            _currentTime.Value += deltaTime;

            if (_currentTime.Value >= _initialTime.Value)
            {
                FilterEnemies();
                DealDamageToEnemies();

                _currentTime.Value = 0;
            }    
        }


        private void FilterEnemies()
        {
            List<Entity> entitiesList = new List<Entity>(_lifeContext.Entities);
            _filtredEnemies = new();

            foreach (Entity entity in entitiesList)
            {
                ICompositeCondition enemyCanApplayDamage = entity.CanApplayDamage;

                if (enemyCanApplayDamage.Evaluate() && entity.Team.Value != _sourceTeam.Value)
                    _filtredEnemies.Add(entity);
            }
        }

        private void DealDamageToEnemies()
        {
            if (_filtredEnemies.Count > _enemiesCount.Value)
            {
                for (int i = 0; i < _enemiesCount.Value; i++)
                {
                    Entity enemy = _filtredEnemies[i];
                    EntitiesHelper.TryTakeDamageFrom(_player, enemy, _damage.Value);
                }
            }
            else
            {
                foreach (Entity enemy in _filtredEnemies)
                {
                    EntitiesHelper.TryTakeDamageFrom(_player, enemy, _damage.Value);
                }
            }
        }
    }
}
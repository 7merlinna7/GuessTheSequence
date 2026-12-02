using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.EntitiesCore.Systems;

namespace Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature.Abilities
{
    public class TargetRegenerationSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<Entity> _target;
        private ReactiveVariable<float> _targetMaxHealth;
        private ReactiveVariable<float> _targetCurrentHealth;

        private ReactiveVariable<float> _targetRegenerationСoefficient;
        private ReactiveVariable<float> _targetRegenerationInitialTime;
        private ReactiveVariable<float> _targetRegenerationCurrentTime;

        private ReactiveVariable<bool> _targetRegenerationIsActive;

        public void OnInit(Entity entity)
        {
            _target = entity.CurrentTarget;

            _targetMaxHealth = _target.Value.MaxHealth;
            _targetCurrentHealth = _target.Value.CurrentHealth;

            _targetRegenerationCurrentTime = entity.TargetRegenerationCurrentTime;
            _targetRegenerationInitialTime = entity.TargetRegenerationInitialTime;
            _targetRegenerationСoefficient = entity.TargetRegenerationСoefficient;
            _targetRegenerationIsActive = entity.TargetRegenerationIsActive;

            RestartTimer();
        }

        public void OnUpdate(float deltaTime)
        {
            if (_target.Value == null || _targetRegenerationIsActive.Value == false)
                return;

            _targetRegenerationCurrentTime.Value += deltaTime;

            if (_targetRegenerationCurrentTime.Value >= _targetRegenerationInitialTime.Value)
            {
                RegenerateTargetHealth();
                RestartTimer();
            }
        }

        private void RegenerateTargetHealth()
        {
            float additionalHealth = _targetMaxHealth.Value * _targetRegenerationСoefficient.Value;
            float newHealth = additionalHealth + _targetCurrentHealth.Value;

            if (newHealth < _targetMaxHealth.Value)
                _targetCurrentHealth.Value = newHealth;
            else
                _targetCurrentHealth.Value = _targetMaxHealth.Value;
        }

        private void RestartTimer() => _targetRegenerationCurrentTime.Value = 0;
    }
}
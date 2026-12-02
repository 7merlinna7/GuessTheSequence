using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;

namespace Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature.Abilities
{
    public class DealDamageToEnemiesIsActive : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class DamageToEnemies : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnemiesCountToDamage : IEntityComponent
    {
        public ReactiveVariable<int> Value;
    }

    public class ResetAbilityEvent : IEntityComponent
    {
        public ReactiveEvent Value;
    }
}
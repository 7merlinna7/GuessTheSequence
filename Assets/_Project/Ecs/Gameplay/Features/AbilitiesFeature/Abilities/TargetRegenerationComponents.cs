using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;

namespace Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature.Abilities
{
    public class TargetRegenerationСoefficient : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TargetRegenerationInitialTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TargetRegenerationCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TargetRegenerationIsActive : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }
}
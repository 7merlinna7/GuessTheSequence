using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;

namespace Assets._Project.Ecs.Gameplay.Features.Player
{
    public class IsPlayer : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class DeadAtEndOfState : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }
}
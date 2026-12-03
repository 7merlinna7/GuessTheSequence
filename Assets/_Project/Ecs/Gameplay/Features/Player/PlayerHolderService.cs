using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using System;

namespace Assets._Project.Ecs.Gameplay.Features.Player
{
    public class PlayerHolderService: IInitializable,IDisposable
    {
        private EntitiesLifeContext _entitiesLifeContext;
        private ReactiveEvent<Entity> _playerRegistred = new();

        private Entity _player;

        public PlayerHolderService(EntitiesLifeContext entitiesLifeContext)
        {
            _entitiesLifeContext = entitiesLifeContext;
        }

        public IReadonlyEvent<Entity> PlayerRegistred => _playerRegistred;

        public Entity Player => _player;

        public void Initialize()
        {
            _entitiesLifeContext.Added += OnEntityAdded;
        }

        private void OnEntityAdded(Entity entity)
        {
            if (entity.HasComponent<IsPlayer>())
            {
                _entitiesLifeContext.Added -= OnEntityAdded;
                _player = entity;
                _playerRegistred?.Invoke(_player);
            }
        }

        public void Dispose()
        {
            _entitiesLifeContext.Added -= OnEntityAdded;
        }
    }
}
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.Features.Player;
using System;

namespace Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature
{
    public class AbilitiesActivatorService : IInitializable, IDisposable
    {
        private PlayerHolderService _playerHolderService;
        IDisposable _playerDisposable;
        private Entity _player;

        public AbilitiesActivatorService(PlayerHolderService playerHolderService)
        {
            _playerHolderService = playerHolderService;
        }

        public void Initialize()
        {
            _playerDisposable = _playerHolderService.PlayerRegistred.Subscribe(InitializePlayer);
        }

        public void Dispose()
        {
            _playerDisposable?.Dispose();
        }

        public void ActivateAbilities()
        {
            if (_player.TryGetTargetRegenerationIsActive(out ReactiveVariable<bool> regenerationIsActive))
                regenerationIsActive.Value = true;

            if (_player.TryGetDealDamageToEnemiesIsActive(out ReactiveVariable<bool> dealDamageIsActive))
            {
                dealDamageIsActive.Value = true;
                _player.ResetAbilityEvent.Invoke();
            }
        }

        public void DeActivateAbilities()
        {
            if (_player.TryGetTargetRegenerationIsActive(out ReactiveVariable<bool> regenerationIsActive))
                regenerationIsActive.Value = false;

            if (_player.TryGetDealDamageToEnemiesIsActive(out ReactiveVariable<bool> dealDamageIsActive))
                dealDamageIsActive.Value = false;
        }

        private void InitializePlayer(Entity entity) => _player = entity;
    }
}
using Assets._Project.Develop.Runtime.Meta.Features;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.UI.Gameplay.AbilitiesShop;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.Features.AbilitiesFeature;
using Assets._Project.Ecs.Gameplay.Features.InputFeature;
using Assets._Project.Ecs.Gameplay.Features.InputFeature.RaycastFeature;
using Assets._Project.Ecs.Gameplay.Features.Player;
using System.Collections.Generic;

namespace Assets._Project.Ecs.Gameplay.States.Player
{
    public class PlayerPreperationState : PlayerGameplayState,IUpdatableState
    {
        private readonly PurchaseAbilitiesChecker _purchaseChecker;
        private readonly GameplayPresentersFactory _gameplayPresentersFactory;
        private AbilitiesActivatorService _abilitiesActivatorService;

        private List<Entity> _createdAbilities = new();
        private Entity _createdAbility;

        private ReactiveVariable<string> _currentAbility = new();

        private AbilitiesShopMenuePanelPresenter _shopPresenter;

        public PlayerPreperationState(
            PlayerGameplayAbilitiesFactory playerAbilitiesFactory,
            PlayerGameplayRayShooter rayShooter,
            PlayerInput playerInput,
            PurchaseAbilitiesChecker purchaseChecker,
            GameplayPresentersFactory presentersFactory,
            AbilitiesActivatorService abilitiesActivatorService) : base(playerAbilitiesFactory, rayShooter, playerInput)
        {
            _purchaseChecker = purchaseChecker;
            _gameplayPresentersFactory = presentersFactory;
            _abilitiesActivatorService = abilitiesActivatorService;
        }
        public override void Enter()
        {
            base.Enter();

            if(_createdAbilities.Count > 0)
            {
                foreach (Entity entity in _createdAbilities)
                    if (entity.HasComponent<DeadAtEndOfState>())
                        entity.IsDead.Value = true;
            }

            _createdAbilities.Clear();
            _createdAbility = null;

            _shopPresenter = _gameplayPresentersFactory.CreateAbilitiesShopMenuePanelPresenter(_currentAbility);
            _shopPresenter.Initialize();
            _abilitiesActivatorService.DeActivateAbilities();
        }

        protected override void OnMouseButtonClicked()
        {
            if(_purchaseChecker.PurchaseActiveAbilitiyBy(_currentAbility.Value))
            _playerAbilitiesFactory.CreateAbilityBy(_currentAbility.Value,_rayShooter.Shoot(), out _createdAbility);

            if(_createdAbility!= null)
                _createdAbilities.Add(_createdAbility);
        }

        public override void Exit()
        {
            base.Exit();
            _shopPresenter.Dispose();
            _abilitiesActivatorService.ActivateAbilities();
        }
    }
}
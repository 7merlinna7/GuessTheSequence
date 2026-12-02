using Assets._Project.Develop.Runtime.Meta.Features;
using Assets._Project.Develop.Runtime.UI;
using Assets._Project.Develop.Runtime.UI.CommonViews.Wallet;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.UI.Gameplay.AbilitiesShop;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using Assets._Project.Ecs.Gameplay.Features.InputFeature;
using Assets._Project.Ecs.Gameplay.Features.InputFeature.RaycastFeature;
using Assets._Project.Ecs.Gameplay.Features.Player;
using UnityEngine;

namespace Assets._Project.Ecs.Gameplay.States.Player
{
    public class PlayerPreperationState : PlayerGameplayState,IUpdatableState
    {
        private readonly PurchaseAbilitiesChecker _purchaseChecker;
        private readonly GameplayPresentersFactory _gameplayPresentersFactory;

        private ReactiveVariable<string> _currentAbility = new();

        private AbilitiesShopMenuePanelPresenter _shopPresenter;

        public PlayerPreperationState(
            PlayerGameplayAbilitiesFactory playerAbilitiesFactory,
            PlayerGameplayRayShooter rayShooter,
            PlayerInput playerInput,
            PurchaseAbilitiesChecker purchaseChecker,
            GameplayPresentersFactory presentersFactory) : base(playerAbilitiesFactory, rayShooter, playerInput)
        {
            _purchaseChecker = purchaseChecker;
            _gameplayPresentersFactory = presentersFactory;
        }
        public override void Enter()
        {
            base.Enter();

            _shopPresenter = _gameplayPresentersFactory.CreateAbilitiesShopMenuePanelPresenter(_currentAbility);
            _shopPresenter.Initialize();

        }

        protected override void OnMouseButtonClicked()
        {
            if(_purchaseChecker.PurchaseActiveAbilitiyBy(_currentAbility.Value))
            _playerAbilitiesFactory.CreateAbilityBy(_currentAbility.Value,_rayShooter.Shoot());
        }

        public override void Exit()
        {
            base.Exit();
            _shopPresenter.Dispose();
        }
    }
}
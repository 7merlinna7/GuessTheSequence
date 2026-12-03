using Assets._Project.Develop.Runtime.Configs.Meta.Abilities;
using Assets._Project.Develop.Runtime.Meta.Features;
using Assets._Project.Develop.Runtime.Meta.Features.UpgaradeAbilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilites.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.UI.MainMenue.ShopPopup
{
    public class ShopPopupPresenter : PopupPresenterBase
    {
        private ShopPopupView _view;
        private MainMenuePresentersFactory _mainMenuePresentersFactory;
        private ICoroutinesPerformer _coroutinesPerformer;
        private PlayerDataProvider _playerDataProvider;

        private PlayerAbilitiesUpgradeConfig _playerStatsUpgradeConfig;
        private UpgradeAbilitiesViewConfig _statsViewConfig;

        private UpgrageAbilitiesService _upgrageAbilitiesService;
        private PurchaseChecker _purchaseChecker;

        private List<AbilityPurchaseView> _abilitiesViewsList;
        private List<AbilityPurchasePresenter> _abilitiesList = new();

        public ShopPopupPresenter(
            ICoroutinesPerformer coroutinesPerformer,
            ShopPopupView view,
            MainMenuePresentersFactory mainMenuePresentersFactory,
            PlayerAbilitiesUpgradeConfig playerStatsUpgradeConfig,
            UpgradeAbilitiesViewConfig statsViewConfig,
            UpgrageAbilitiesService upgrageAbilitiesService,
            PurchaseChecker purchaseChecker,
            PlayerDataProvider playerDataProvider) : base(coroutinesPerformer)
        {
            _view = view;
            _mainMenuePresentersFactory = mainMenuePresentersFactory;
            _playerStatsUpgradeConfig = playerStatsUpgradeConfig;
            _statsViewConfig = statsViewConfig;
            _upgrageAbilitiesService = upgrageAbilitiesService;
            _purchaseChecker = purchaseChecker;
            _coroutinesPerformer = coroutinesPerformer;
            _playerDataProvider = playerDataProvider;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();

            _abilitiesViewsList = new List<AbilityPurchaseView>( _view.AbilitiesViews);
            CreateAbilitiesPurchasesList();
            CheckAlreadyPurchaseAbilities();
        }

        public override void Dispose()
        {
            base.Dispose();

            foreach (AbilityPurchasePresenter presenter in _abilitiesList)
            {
                presenter.OnPurchaseClick -= TryPurchaseUpgradeFor;
            }
        }

        private void CheckAlreadyPurchaseAbilities()
        {
            foreach (AbilityPurchasePresenter presenter in _abilitiesList)
            {
                if (_upgrageAbilitiesService.GetAbilityLevelFor(presenter.AbilityType).Value > 0)
                    presenter.AbilityPurchased();
            }
        }

        private void CreateAbilitiesPurchasesList()
        {
            for (int i = 0; i < _abilitiesViewsList.Count; i++)
            {
                AbilityPurchaseView view = _abilitiesViewsList[i];
                AbilityViewConfig viewConfig = _statsViewConfig.AbilitiesShowDatas[i];
                AbilityUpgradeCostConfig upgradeCostConfig = _playerStatsUpgradeConfig.GetAbilityConfig(viewConfig.Type);

                AbilityPurchasePresenter abilityPresenter = _mainMenuePresentersFactory.CreateAbilityPurchasePresenter(view,viewConfig,upgradeCostConfig);

                _abilitiesList.Add(abilityPresenter);

                abilityPresenter.Initialize();

                abilityPresenter.OnPurchaseClick += TryPurchaseUpgradeFor;
            } 
        }

        private void TryPurchaseUpgradeFor(AbilityTypes ability,AbilityPurchasePresenter presenter)
        {
            _upgrageAbilitiesService.TryGetUpgradeCostFor(ability, out CurrencyTypes currencyType,out int cost);

            if (_purchaseChecker.TryPurchase(currencyType, cost))
            {
                _upgrageAbilitiesService.TryUpgradeAbility(ability);
                presenter.AbilityPurchased();

                _coroutinesPerformer.StartPerform(_playerDataProvider.SaveAcync());
            }
        }
    }
}
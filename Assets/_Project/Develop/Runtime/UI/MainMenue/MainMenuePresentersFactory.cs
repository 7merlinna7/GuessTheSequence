using Assets._Project.Develop.Runtime.Configs.Meta.Abilities;
using Assets._Project.Develop.Runtime.Configs.Meta.AbilitiesUpgradeShop;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features;
using Assets._Project.Develop.Runtime.Meta.Features.UpgaradeAbilities;
using Assets._Project.Develop.Runtime.Meta.Infrastructure;
using Assets._Project.Develop.Runtime.UI.MainMenue.ShopPopup;
using Assets._Project.Develop.Runtime.Utilites.ConfigsManagment;
using Assets._Project.Develop.Runtime.Utilites.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;

namespace Assets._Project.Develop.Runtime.UI.MainMenue
{
    public class MainMenuePresentersFactory 
    {
        private readonly DIContainer _container;

        public MainMenuePresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public ShopPopupPresenter CreateShopPopupPresenter(ShopPopupView view)
        {
            return new ShopPopupPresenter(
                _container.Resolve<ICoroutinesPerformer>(),
                view,
                this,
                _container.Resolve<ConfigsProviderService>().GetConfig<PlayerAbilitiesUpgradeConfig>(),
                _container.Resolve<ConfigsProviderService>().GetConfig<UpgradeAbilitiesViewConfig>(),
                _container.Resolve<UpgrageAbilitiesService>(),
                _container.Resolve<PurchaseChecker>(),
                _container.Resolve<PlayerDataProvider>()
                );
        }

        public AbilityPurchasePresenter CreateAbilityPurchasePresenter(AbilityPurchaseView view,AbilityViewConfig abilityConfig,AbilityUpgradeCostConfig upgradeCostConfig)
        {
            return new AbilityPurchasePresenter(
                view,
                abilityConfig,
                _container.Resolve<ConfigsProviderService>().GetConfig<CurrencyIconsConfig>(),
                upgradeCostConfig,
                _container.Resolve<ConfigsProviderService>().GetConfig<PurchaseButtonConfig>()
                );
        }

        public MainMenueScreenPresenter CreateMainMenueScreen(MainMenueScreenView view)
        {
            return new MainMenueScreenPresenter(
                view,
                _container.Resolve<MainMenuePopupService>(),
                _container.Resolve<ProjectPresentersFactory>(),
                _container.Resolve<MainMenu>(),
                _container.Resolve<PurchaseChecker>(),
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<ICoroutinesPerformer>());
        }
    }
}
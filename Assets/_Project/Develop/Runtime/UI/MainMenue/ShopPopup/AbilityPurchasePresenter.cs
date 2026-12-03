using Assets._Project.Develop.Runtime.Configs.Meta.Abilities;
using Assets._Project.Develop.Runtime.Configs.Meta.AbilitiesUpgradeShop;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenue.ShopPopup
{
    public class AbilityPurchasePresenter : IPresenter
    {
        public event Action<AbilityTypes,AbilityPurchasePresenter> OnPurchaseClick;
        public AbilityTypes AbilityType { get; private set; }

        private AbilityPurchaseView _view;
        private AbilityViewConfig _config;
        private CurrencyIconsConfig _currencyIconsConfig;
        private AbilityUpgradeCostConfig _upgradeCostConfig;

        private Sprite _purchased;
        private Sprite _notPurchased;

        public AbilityPurchasePresenter(
            AbilityPurchaseView view,
            AbilityViewConfig config,
            CurrencyIconsConfig currencyIconsConfig,
            AbilityUpgradeCostConfig upgradeCostConfig,
            PurchaseButtonConfig purchaseButtonConfig)
        {
            _view = view;
            _config = config;
            _currencyIconsConfig = currencyIconsConfig;
            _upgradeCostConfig = upgradeCostConfig;

            _purchased = purchaseButtonConfig.PurchasedButtonSprite;
            _notPurchased = purchaseButtonConfig.NotPurchasedButtonSprite;
        }

        public void Initialize()
        {
            AbilityType = _upgradeCostConfig.Type;

            _view.SetAbilityName(_config.Name);
            _view.SetAbilityDescription(_config.Description);
            _view.SetAbilityIcon(_config.Sprite);
            _view.SetAbilityCost(_upgradeCostConfig.UpgradeToNextLevelCost[0].ToString());
            _view.SetCurrencyIcon(_currencyIconsConfig.GetSpriteFor(_upgradeCostConfig.CostType));
            _view.SetPurchaseStatusIcon(_notPurchased);

            _view.OnPurchaseButtonClick += OnPurchaseButtonClick;
        }

        public void Dispose()
        {
            _view.OnPurchaseButtonClick -= OnPurchaseButtonClick;
        }

        public void AbilityPurchased()
        {
            _view.DeactivateButton();
            SetAbilityPurchasedIcon();
        }

        private void SetAbilityPurchasedIcon() => _view.SetPurchaseStatusIcon(_purchased);

        private void OnPurchaseButtonClick() => OnPurchaseClick?.Invoke(AbilityType,this);
    }
}
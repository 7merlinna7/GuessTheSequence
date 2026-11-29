using Assets._Project.Develop.Runtime.Configs.Gameplay.Abilities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Buttons;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.AbilitiesShop
{
    public class AbilitySelectButtonPresenter : IPresenter
    {
        public event Action<string> OnClick;

        private AbilitySelectButtonView _view;
        private ActiveAbilityConfig _config;
        private CurrencyIconsConfig _currencyIconsConfig;

        private Sprite _buttonSprite;
        private Sprite _buttonPressedSprite;

        public string AbilityID { get; private set; }
        public bool ButtonIsPressed { get; private set; }


        public AbilitySelectButtonPresenter(
            AbilitySelectButtonView view,
            ActiveAbilityConfig config,
            CurrencyIconsConfig currencyIconsConfig,
            AbilitySelectButtonConfig buttonConfig)
        {
            _view = view;
            _config = config;
            _currencyIconsConfig = currencyIconsConfig;
            
            _buttonSprite = buttonConfig.ButtonSprite;
            _buttonPressedSprite = buttonConfig.ButtonPressedSprite;

            AbilityID = config.ID;
        }

        public void Initialize()
        {
            _view.SetAbilityIcon(_config.Icon);
            _view.SetAbilityPrice(_config.Price.ToString());
            _view.SetCurrencyIcon(_currencyIconsConfig.GetSpriteFor(_config.CurrencyType));

            _view.SetButtonIcon(_buttonSprite);

            _view.OnButtonClick += OnButtonClicked;
        }

        public void Dispose()
        {
            _view.OnButtonClick -= OnButtonClicked;
        }

        private void OnButtonClicked()
        {
            if(ButtonIsPressed)
                UnpressButton();
            else
                PressButton();

            OnClick?.Invoke(AbilityID);
        }

        public void UnpressButton()
        {
            ButtonIsPressed = false;
            _view.SetButtonIcon(_buttonSprite);
        }

        private void PressButton()
        {
            ButtonIsPressed = true;
            _view.SetButtonIcon(_buttonPressedSprite);
        }
    }
}
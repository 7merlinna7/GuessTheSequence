using Assets._Project.Develop.Runtime.Configs.Gameplay.Abilities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Buttons;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.AbilitiesShop
{
    public class AbilitiesShopMenuePanelPresenter : IPresenter
    {
        private readonly GameplayPresentersFactory _presentersFactory;

        private AbilitiesShopMenuePanelView _view;

        private CurrencyIconsConfig _currencyIconsConfig;
        private AbilitySelectButtonConfig _buttonConfig;
        private ActiveAbilitiesConfigsContainer _abilitiesConfigs;

        private List<AbilitySelectButtonPresenter> _buttonPresenters;

        private ReactiveVariable<string> _abilityID;

        public AbilitiesShopMenuePanelPresenter(
            GameplayPresentersFactory presentersFactory,
            AbilitiesShopMenuePanelView view,
            CurrencyIconsConfig currencyIconsConfig,
            AbilitySelectButtonConfig buttonConfig,
            ActiveAbilitiesConfigsContainer abilitiesConfigs)
        {
            _presentersFactory = presentersFactory;
            _view = view;
            _currencyIconsConfig = currencyIconsConfig;
            _buttonConfig = buttonConfig;
            _abilitiesConfigs = abilitiesConfigs;
        }

        public void Initialize()
        {
            CreateButtonsPresenters();


        }

        public void Dispose()
        {
            throw new System.NotImplementedException();
        }

        private void AnyButtonClicked(string abilityID)
        {
            foreach (AbilitySelectButtonPresenter presenter in _buttonPresenters)
            {
                if (presenter.AbilityID != abilityID && presenter.ButtonIsPressed == true)
                    presenter.UnpressButton();
            }

            _abilityID.Value = abilityID;
        }

        private void CreateButtonsPresenters()
        {
            for (int i = 0; i < _abilitiesConfigs.AbilityConfigs.Count - 1; i++)
            {
                AbilitySelectButtonView view = _view.AbilitiesList[i];
                ActiveAbilityConfig config = _abilitiesConfigs.AbilityConfigs[i];

                AbilitySelectButtonPresenter presenter = _presentersFactory.CreateAbilitySelectButtonPresenter(
                    view, config, _currencyIconsConfig, _buttonConfig);

                _buttonPresenters.Add(presenter);
            }
        }
    }
}
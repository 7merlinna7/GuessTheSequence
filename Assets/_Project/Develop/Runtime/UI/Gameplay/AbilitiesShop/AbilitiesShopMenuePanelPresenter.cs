using Assets._Project.Develop.Runtime.Configs.Gameplay.Abilities;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.AbilitiesShop
{
    public class AbilitiesShopMenuePanelPresenter : IPresenter
    {
        private readonly GameplayPresentersFactory _presentersFactory;

        private AbilitiesShopMenuePanelView _view;
        private ActiveAbilitiesConfigsContainer _abilitiesConfigs;

        private List<AbilitySelectButtonPresenter> _buttonPresenters = new();

        private ReactiveVariable<string> _abilityID;

        private string _abilityNotSelectedID = "None";

        public AbilitiesShopMenuePanelPresenter(
            GameplayPresentersFactory presentersFactory,
            AbilitiesShopMenuePanelView view,
            ActiveAbilitiesConfigsContainer abilitiesConfigs,
            ReactiveVariable<string> currentAbility)
        {
            _presentersFactory = presentersFactory;
            _view = view;
            _abilitiesConfigs = abilitiesConfigs;
            _abilityID = currentAbility;
        }

        public void Initialize()
        {
            CreateButtonsPresenters();
            _abilityID.Value = _abilityNotSelectedID;
        }

        public void Dispose()
        {
            foreach (AbilitySelectButtonPresenter presenter in _buttonPresenters)
                presenter.OnClick -= AnyButtonClicked;

            _buttonPresenters.Clear();

            GameObject.Destroy(_view.gameObject);
        }

        private void AnyButtonClicked(string abilityID)
        {
            foreach (AbilitySelectButtonPresenter presenter in _buttonPresenters)
            {
                if (presenter.AbilityID != abilityID && presenter.ButtonIsPressed == true)
                    presenter.UnpressButton();
            }


            if (abilityID.Equals(_abilityID.Value))
                _abilityID.Value = _abilityNotSelectedID;
            else
                _abilityID.Value = abilityID;
        }

        private void CreateButtonsPresenters()
        {
            for (int i = 0; i < _abilitiesConfigs.AbilityConfigs.Count; i++)
            {
                AbilitySelectButtonView view = _view.AbilitiesList[i];
                ActiveAbilityConfig config = _abilitiesConfigs.AbilityConfigs[i];

                AbilitySelectButtonPresenter presenter = _presentersFactory.CreateAbilitySelectButtonPresenter(
                    view, config);

                _buttonPresenters.Add(presenter);

                presenter.OnClick += AnyButtonClicked;

                presenter.Initialize();
            }
        }
    }
}
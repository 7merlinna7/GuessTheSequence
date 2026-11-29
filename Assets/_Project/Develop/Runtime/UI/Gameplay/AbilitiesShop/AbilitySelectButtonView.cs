using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.AbilitiesShop
{
    public class AbilitySelectButtonView :MonoBehaviour, IView
    {
        public event Action OnButtonClick;

        [SerializeField] private TMP_Text _abilityPriceText;
        [SerializeField] private Image _abilityIcon;
        [SerializeField] private Image _currencyIcon;
        [SerializeField] private Image _buttonIcon;

        public void SetAbilityPrice(string value) => _abilityPriceText.text = value;

        public void SetAbilityIcon(Sprite icon) => _abilityIcon.sprite = icon;

        public void SetCurrencyIcon(Sprite icon) => _currencyIcon.sprite = icon;

        public void SetButtonIcon(Sprite icon) => _buttonIcon.sprite = icon;

        public void OnButtonCkick() => OnButtonClick?.Invoke();
    }
}
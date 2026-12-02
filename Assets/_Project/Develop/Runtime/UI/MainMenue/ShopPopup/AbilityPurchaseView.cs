using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.MainMenue.ShopPopup
{
    public class AbilityPurchaseView : MonoBehaviour, IView
    {
        public event Action OnPurchaseButtonClick;

        [SerializeField] private TMP_Text _abilityName;
        [SerializeField] private TMP_Text _abilityDescription;
        [SerializeField] private Image _abilityIcon;

        [SerializeField] private TMP_Text _abilityCost;
        [SerializeField] private Image _currencyIcon;

        [SerializeField] private Image _purchaseStatusIcon;

        [SerializeField] private Button _purchaseButton;

        public void SetAbilityName(string abilityName) => _abilityName.text = abilityName;

        public void SetAbilityDescription(string description) => _abilityDescription.text = description;

        public void SetAbilityIcon(Sprite abilityIcon) => _abilityIcon.sprite = abilityIcon;

        public void SetAbilityCost(string abilityCost) => _abilityCost.text = abilityCost;

        public void SetCurrencyIcon(Sprite currencyIcon) => _currencyIcon.sprite = currencyIcon;

        public void SetPurchaseStatusIcon(Sprite statusIcon) => _purchaseStatusIcon.sprite = statusIcon;

        public void DeactivateButton() => _purchaseButton.interactable = false;

        public void OnPurchaseButtonClicked() => OnPurchaseButtonClick?.Invoke();
    }
}
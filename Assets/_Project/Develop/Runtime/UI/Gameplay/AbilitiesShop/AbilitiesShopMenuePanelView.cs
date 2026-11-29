using Assets._Project.Develop.Runtime.UI.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.AbilitiesShop
{
    public class AbilitiesShopMenuePanelView :MonoBehaviour, IView
    {
        [SerializeField] private List<AbilitySelectButtonView> _abilitiesList;

        public IReadOnlyList<AbilitySelectButtonView> AbilitiesList => _abilitiesList;
    }
}
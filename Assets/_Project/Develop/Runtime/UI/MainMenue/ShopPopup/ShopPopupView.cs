using Assets._Project.Develop.Runtime.UI.Core;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenue.ShopPopup
{
    public class ShopPopupView : PopupViewBase
    {

        [SerializeField] private List<AbilityPurchaseView> _abilities;

        public IReadOnlyList<AbilityPurchaseView> AbilitiesViews => _abilities;

        protected override void ModifyShowAnimation(Sequence animation)
        {
            base.ModifyShowAnimation(animation);
        }
    }
}
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.AbilitiesUpgradeShop
{
    [CreateAssetMenu(menuName = "Configs/Meta/UI/Buttons/PurchaseButtonConfig", fileName = "PurchaseButtonConfig")]
    public class PurchaseButtonConfig : ScriptableObject
    {
        [field: SerializeField] public Sprite PurchasedButtonSprite { get; private set; }
        [field: SerializeField] public Sprite NotPurchasedButtonSprite { get; private set; }
    }
}
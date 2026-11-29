using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Abilities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Abilities/ActiveAbilityConfig", fileName = "ActiveAbilityConfig")]
    public class ActiveAbilityConfig : AbilityConfig
    {
        [field: SerializeField] public int Price { get; private set; }
        [field: SerializeField] public CurrencyTypes CurrencyType { get; private set; }
    }
}
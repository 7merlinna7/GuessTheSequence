using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Abilities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Abilities/ActiveAbilitiesConfigsContainer", fileName = "ActiveAbilitiesConfigsContainer")]
    public class ActiveAbilitiesConfigsContainer : ScriptableObject
    {
        [field: SerializeField] public List<ActiveAbilityConfig> AbilityConfigs;
    }
}
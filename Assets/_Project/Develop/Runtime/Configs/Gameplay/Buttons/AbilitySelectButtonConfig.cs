using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Buttons
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/UI/Buttons/AbilitySelectButtonConfig", fileName = "AbilitySelectButtonConfig")]
    public class AbilitySelectButtonConfig : ScriptableObject
    {
        [field: SerializeField] public Sprite ButtonSprite { get; private set; }
        [field: SerializeField] public Sprite ButtonPressedSprite { get; private set; }
    }
}
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.Wallet
{
    [CreateAssetMenu(menuName = "Configs/Meta/StartWalletConfig", fileName = "StartWalletConfig")]
    public class StartWalletConfig : ScriptableObject
    {
        [field: SerializeField] public int WalletGoldBalance {  get; private set; }
        [field: SerializeField] public int WalletDiamondsBalance {  get; private set; }
    }
}
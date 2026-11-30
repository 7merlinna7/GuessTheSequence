using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Utilities.DataManagement
{
    public class PlayerData : ISaveData
    {
        public Dictionary<CurrencyTypes, int> WalletData;
        public int WinsCountData;
        public int DefeatCountData;
        public Dictionary<AbilityTypes, int> AbilitiesUpgradeLevel;
    }
}
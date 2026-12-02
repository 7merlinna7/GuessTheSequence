using Assets._Project.Develop.Runtime.Configs.Gameplay.Abilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Ecs.Gameplay.Features.StatsFeature;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Meta.Features
{
    public class PurchaseAbilitiesChecker 
    {
        private WalletService _wallet;
        private ActiveAbilitiesConfigsContainer _abilitiesConfigs;
        private Dictionary<string,AbilityInfo> _abilitiesPrices = new();

        private string _noneAbilityID = "None";

        public PurchaseAbilitiesChecker(WalletService wallet, ActiveAbilitiesConfigsContainer abilitiesConfigs)
        {
            _wallet = wallet;
            _abilitiesConfigs = abilitiesConfigs;

            InitializeAbilitiesInfo();
        }

        public bool TryPurchase(CurrencyTypes currency,int price)
        {
            if(_wallet.Enough(currency,price))
            {
                _wallet.Spend(currency,price);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool PurchaseActiveAbilitiyBy(string abilityId)
        {
            if(abilityId.Equals(_noneAbilityID))
                return false;

            CurrencyTypes currencyType = _abilitiesPrices[abilityId].CurrencyType;
            int price = _abilitiesPrices[abilityId].Price;

            if (_wallet.Enough(currencyType, price))
            {
                _wallet.Spend(currencyType, price);
                return true ;
            }
            else
            {
                return false ;
            }
        }

        private void InitializeAbilitiesInfo()
        {
            for (int i = 0; i < _abilitiesConfigs.AbilityConfigs.Count; i++)
            {
                ActiveAbilityConfig config = _abilitiesConfigs.AbilityConfigs[i];

                AbilityInfo info = new AbilityInfo(config.CurrencyType, config.Price);

                _abilitiesPrices.Add(config.ID, info);
            }
        }

        private class AbilityInfo
        {
            public AbilityInfo(CurrencyTypes currencyType, int price)
            {
                CurrencyType = currencyType;
                Price = price;
            }

            public CurrencyTypes CurrencyType { get;}
            public int Price { get;}
        }
    }
}
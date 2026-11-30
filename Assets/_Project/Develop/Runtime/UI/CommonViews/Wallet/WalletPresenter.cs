using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.UI.CommonViews.Wallet
{
    public class WalletPresenter : IPresenter
    {
        private readonly ProjectPresentersFactory _projectPresentersFactory;
        private readonly ViewsFactory _viewsFactory;
        private readonly WalletService _wallet;

        private IconTextListView _view;
        private CurrencyPresenter _currencyGoldPresenter;

        private List<CurrencyPresenter> _childPresenters = new();

        public WalletPresenter(ProjectPresentersFactory projectPresentersFactory, ViewsFactory viewsFactory, WalletService wallet,IconTextListView view)
        {
            _projectPresentersFactory = projectPresentersFactory;
            _viewsFactory = viewsFactory;
            _wallet = wallet;
            _view = view;
        }

        public void Initialize()
        {
            foreach (CurrencyTypes currency in _wallet.AvailableCurrencies())
            {
                CreateCurrencyBy(currency);
            }
        }

        public void Dispose()
        {
            foreach (CurrencyPresenter presenter in _childPresenters)
                presenter?.Dispose();

            _childPresenters.Clear();
        }

        private void CreateCurrencyBy(CurrencyTypes currencyType)
        {
            IconTextView currencyTextView = _viewsFactory.Create<IconTextView>(ViewIDs.CurrencyView,_view.transform);
            CurrencyPresenter presenter = _projectPresentersFactory.CreateCurrencyPresenter(currencyTextView, _wallet.GetCurrency(currencyType), currencyType);
            presenter.Initialize();
            _childPresenters.Add(presenter);
        }
    }
}
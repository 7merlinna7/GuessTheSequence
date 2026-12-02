using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.UI.Gameplay.ResultPopups;
using Assets._Project.Develop.Runtime.UI.MainMenue.ShopPopup;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenue
{
    public class MainMenuePopupService : PopupService
    {
        private readonly ScreenUIRoot _uiRoot;
        private readonly MainMenuePresentersFactory _mainMenuePresentersFactory;

        public MainMenuePopupService(
            ViewsFactory viewsFactory,
            ProjectPresentersFactory presentersFactory,
            MainMenuePresentersFactory mainMenuePresentersFactory,
            ScreenUIRoot uiRoot) 
            : base(viewsFactory, presentersFactory)
        {
            _uiRoot = uiRoot;
            _mainMenuePresentersFactory = mainMenuePresentersFactory;
        }

        protected override Transform PopupLayer => _uiRoot.PopupsLayer;

        public ShopPopupPresenter OpenShopPopup(Action closedCallback = null)
        {
            ShopPopupView view = ViewsFactory.Create<ShopPopupView>(ViewIDs.ShopPopupView, PopupLayer);

            ShopPopupPresenter popup = _mainMenuePresentersFactory.CreateShopPopupPresenter(view);

            OnPopupCreated(popup, view, closedCallback);

            return popup;
        }
    }
}
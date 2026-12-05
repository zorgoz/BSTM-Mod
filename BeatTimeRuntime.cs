using System;
using HarmonyLib;
using HMUI;
using UnityEngine;

namespace BeatTime
{
    internal static class BeatTimeRuntime
    {
        private static FlowCoordinator _flow;
        private static NavigationController _navigation;
        private static BeatTimeClockUi _clock;
        private static ViewController _resultsView;
        private static BeatTimeClockUi _resultsClock;
        private static PauseMenuManager _pauseMenu;
        private static BeatTimeClockUi _pauseClock;
        private static ViewController _onlineView;
        private static BeatTimeClockUi _onlineClock;

        internal static void RunSafely(string operation, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                Plugin.Log.Error($"BeatTime could not {operation}: {exception}");
                Shutdown();
            }
        }

        internal static void SelectionFlowActivated(LevelSelectionFlowCoordinator flow, bool addedToHierarchy)
        {
            var selectionFlow = Classify(flow);
            if (!BeatTimeSelectionPolicy.ShouldDisplay(selectionFlow, addedToHierarchy, true))
                return;

            Shutdown();
            var navigation = ReadNavigation(flow);
            if (navigation == null)
                throw new InvalidOperationException("The flow's level selection navigation controller is unavailable.");

            _flow = flow;
            _navigation = navigation;
            _clock = new BeatTimeClockUi(navigation);
            _clock.Attach();
            _clock.SetVisible(true);
        }

        internal static void CampaignFlowActivated(CampaignFlowCoordinator flow, bool addedToHierarchy)
        {
            if (!BeatTimeSelectionPolicy.ShouldDisplay(
                    BeatTimeSelectionFlow.Campaign, addedToHierarchy, true))
                return;

            Shutdown();
            var navigation = Read<MissionSelectionNavigationController>(
                flow, typeof(CampaignFlowCoordinator), "_missionSelectionNavigationController");
            if (navigation == null)
                throw new InvalidOperationException("Campaign's mission selection navigation controller is unavailable.");

            _flow = flow;
            _navigation = navigation;
            _clock = new BeatTimeClockUi(navigation);
            _clock.Attach();
            _clock.SetVisible(true);
        }

        internal static void SelectionFlowDeactivated(FlowCoordinator flow,
            bool removedFromHierarchy)
        {
            if (flow != _flow)
                return;
            if (removedFromHierarchy)
                Shutdown();
            else
                _clock?.SetVisible(false);
        }

        internal static void SelectionNavigationActivated(NavigationController navigation)
        {
            if (navigation == _navigation)
                _clock?.SetVisible(true);
        }

        internal static void SelectionNavigationDeactivated(NavigationController navigation)
        {
            if (navigation == _navigation)
                _clock?.SetVisible(false);
        }

        internal static void TopViewWillChange(LevelSelectionFlowCoordinator flow, ViewController newViewController)
        {
            if (flow != _flow)
                return;
            var visible = BeatTimeSelectionPolicy.ShouldDisplay(
                Classify(flow), true, newViewController == _navigation);
            _clock?.SetVisible(visible);
        }

        internal static void CampaignTopViewWillChange(CampaignFlowCoordinator flow,
            ViewController newViewController)
        {
            if (flow != _flow)
                return;
            _clock?.SetVisible(BeatTimeSelectionPolicy.ShouldDisplay(
                BeatTimeSelectionFlow.Campaign, true, newViewController == _navigation));
        }

        internal static void ResultsActivated(ViewController view, Type declaringType, string buttonField)
        {
            if (view == null || !BeatTimeSelectionPolicy.ShouldDisplay(
                    BeatTimeSelectionFlow.Results, true, true))
                return;
            DisposeResults();
            var button = Read<UnityEngine.UI.Button>(view, declaringType, buttonField);
            var template = button?.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (template == null)
                throw new InvalidOperationException(declaringType.Name + "'s native action button has no TextMeshPro label.");

            _resultsView = view;
            _resultsClock = new BeatTimeClockUi(view.transform, template);
            _resultsClock.Attach();
            _resultsClock.SetVisible(true);
        }

        internal static void ResultsDeactivated(ViewController view)
        {
            if (view == _resultsView)
                DisposeResults();
        }

        internal static void OnlineViewActivated(ViewController view,
            BeatTimeSelectionFlow flow, Type declaringType, string buttonField,
            bool matchTemplateFontSize)
        {
            if (view == null || !BeatTimeSelectionPolicy.ShouldDisplay(flow, true, true))
                return;
            if (view == _onlineView && _onlineClock != null)
            {
                _onlineClock.SetVisible(true);
                return;
            }

            DisposeOnline();
            var button = Read<UnityEngine.UI.Button>(view, declaringType, buttonField);
            var template = button?.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (template == null)
                throw new InvalidOperationException(declaringType.Name + "'s native action button has no TextMeshPro label.");

            _onlineView = view;
            _onlineClock = new BeatTimeClockUi(view.transform, template, matchTemplateFontSize);
            _onlineClock.Attach();
            _onlineClock.SetVisible(true);
        }

        internal static void OnlineViewDeactivated(ViewController view)
        {
            if (view == _onlineView)
                DisposeOnline();
        }

        internal static void PauseMenuShown(PauseMenuManager pauseMenu)
        {
            if (pauseMenu == null || !BeatTimeSelectionPolicy.ShouldDisplay(
                    BeatTimeSelectionFlow.Paused, true, true))
                return;
            if (_pauseMenu == pauseMenu && _pauseClock != null)
            {
                _pauseClock.SetVisible(true);
                return;
            }

            DisposePause();
            var parent = Read<Transform>(pauseMenu, typeof(PauseMenuManager),
                "_pauseContainerTransform");
            var button = Read<UnityEngine.UI.Button>(pauseMenu, typeof(PauseMenuManager),
                "_continueButton");
            var template = button?.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (parent == null || template == null)
                throw new InvalidOperationException("The pause menu's native clock anchor or text template is unavailable.");

            _pauseMenu = pauseMenu;
            _pauseClock = new BeatTimeClockUi(parent, template);
            _pauseClock.Attach();
            _pauseClock.SetVisible(true);
        }

        internal static void PauseMenuHidden(PauseMenuManager pauseMenu)
        {
            if (pauseMenu == _pauseMenu)
                DisposePause();
        }

        internal static void Shutdown()
        {
            var clock = _clock;
            _clock = null;
            clock?.Dispose();
            _navigation = null;
            _flow = null;
            DisposeResults();
            DisposePause();
            DisposeOnline();
        }

        private static BeatTimeSelectionFlow Classify(LevelSelectionFlowCoordinator flow)
        {
            if (flow is SoloFreePlayFlowCoordinator)
                return BeatTimeSelectionFlow.Solo;
            if (flow is PartyFreePlayFlowCoordinator)
                return BeatTimeSelectionFlow.Party;
            if (flow is MultiplayerLevelSelectionFlowCoordinator)
                return BeatTimeSelectionFlow.OnlineLevelSelection;
            return BeatTimeSelectionFlow.Other;
        }

        private static LevelSelectionNavigationController ReadNavigation(LevelSelectionFlowCoordinator flow)
        {
            return Read<LevelSelectionNavigationController>(
                flow, typeof(LevelSelectionFlowCoordinator), "levelSelectionNavigationController");
        }

        private static T Read<T>(object instance, Type declaringType, string fieldName) where T : class
        {
            if (instance == null)
                return null;
            var field = AccessTools.Field(declaringType, fieldName);
            if (field == null)
                throw new MissingFieldException(declaringType.FullName, fieldName);
            return field.GetValue(instance) as T;
        }

        private static void DisposeResults()
        {
            var clock = _resultsClock;
            _resultsClock = null;
            clock?.Dispose();
            _resultsView = null;
        }

        private static void DisposePause()
        {
            var clock = _pauseClock;
            _pauseClock = null;
            clock?.Dispose();
            _pauseMenu = null;
        }

        private static void DisposeOnline()
        {
            var clock = _onlineClock;
            _onlineClock = null;
            clock?.Dispose();
            _onlineView = null;
        }
    }
}

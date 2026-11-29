using System;
using HarmonyLib;
using HMUI;

namespace BeatTime
{
    internal static class BeatTimeRuntime
    {
        private static FlowCoordinator _flow;
        private static NavigationController _navigation;
        private static BeatTimeClockUi _clock;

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

        internal static void Shutdown()
        {
            var clock = _clock;
            _clock = null;
            clock?.Dispose();
            _navigation = null;
            _flow = null;
        }

        private static BeatTimeSelectionFlow Classify(LevelSelectionFlowCoordinator flow)
        {
            if (flow is SoloFreePlayFlowCoordinator)
                return BeatTimeSelectionFlow.Solo;
            if (flow is PartyFreePlayFlowCoordinator)
                return BeatTimeSelectionFlow.Party;
            if (flow is MultiplayerLevelSelectionFlowCoordinator)
                return BeatTimeSelectionFlow.Online;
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
    }
}

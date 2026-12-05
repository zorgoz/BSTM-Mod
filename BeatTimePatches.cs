using HarmonyLib;
using HMUI;

namespace BeatTime
{
    [HarmonyPatch(typeof(LevelSelectionFlowCoordinator), "DidActivate")]
    internal static class SelectionFlowActivatedPatch
    {
        private static void Postfix(LevelSelectionFlowCoordinator __instance, bool addedToHierarchy)
        {
            BeatTimeRuntime.RunSafely("attach the clock",
                () => BeatTimeRuntime.SelectionFlowActivated(__instance, addedToHierarchy));
        }
    }

    [HarmonyPatch(typeof(LevelSelectionFlowCoordinator), "DidDeactivate")]
    internal static class SelectionFlowDeactivatedPatch
    {
        private static void Postfix(LevelSelectionFlowCoordinator __instance, bool removedFromHierarchy)
        {
            BeatTimeRuntime.RunSafely("hide the clock",
                () => BeatTimeRuntime.SelectionFlowDeactivated(__instance, removedFromHierarchy));
        }
    }

    [HarmonyPatch(typeof(LevelSelectionFlowCoordinator), "TopViewControllerWillChange")]
    internal static class SelectionFlowViewChangedPatch
    {
        private static void Postfix(LevelSelectionFlowCoordinator __instance, ViewController newViewController)
        {
            BeatTimeRuntime.RunSafely("update clock visibility",
                () => BeatTimeRuntime.TopViewWillChange(__instance, newViewController));
        }
    }

    [HarmonyPatch(typeof(LevelSelectionNavigationController), "DidActivate")]
    internal static class SelectionNavigationActivatedPatch
    {
        private static void Postfix(LevelSelectionNavigationController __instance)
        {
            BeatTimeRuntime.RunSafely("show the clock",
                () => BeatTimeRuntime.SelectionNavigationActivated(__instance));
        }
    }

    [HarmonyPatch(typeof(LevelSelectionNavigationController), "DidDeactivate")]
    internal static class SelectionNavigationDeactivatedPatch
    {
        private static void Postfix(LevelSelectionNavigationController __instance)
        {
            BeatTimeRuntime.RunSafely("hide the clock",
                () => BeatTimeRuntime.SelectionNavigationDeactivated(__instance));
        }
    }

    [HarmonyPatch(typeof(JoiningLobbyViewController), "DidActivate")]
    internal static class JoiningLobbyActivatedPatch
    {
        private static void Postfix(JoiningLobbyViewController __instance)
        {
            BeatTimeRuntime.RunSafely("attach the online waiting-room clock",
                () => BeatTimeRuntime.OnlineViewActivated(
                    __instance, BeatTimeSelectionFlow.OnlineLobby,
                    typeof(JoiningLobbyViewController),
                    "_cancelJoiningButton", true));
        }
    }

    [HarmonyPatch(typeof(LobbySetupViewController), "DidActivate")]
    internal static class LobbySetupActivatedPatch
    {
        private static void Postfix(LobbySetupViewController __instance)
        {
            BeatTimeRuntime.RunSafely("attach the online lobby clock",
                () => BeatTimeRuntime.OnlineViewActivated(
                    __instance, BeatTimeSelectionFlow.OnlineLobby,
                    typeof(LobbySetupViewController),
                    "_startGameReadyButton", true));
        }
    }

    [HarmonyPatch(typeof(ViewController), "DidDeactivate")]
    internal static class OnlineViewDeactivatedPatch
    {
        private static void Postfix(ViewController __instance)
        {
            BeatTimeRuntime.OnlineViewDeactivated(__instance);
        }
    }

    [HarmonyPatch(typeof(CampaignFlowCoordinator), "DidActivate")]
    internal static class CampaignFlowActivatedPatch
    {
        private static void Postfix(CampaignFlowCoordinator __instance, bool addedToHierarchy)
        {
            BeatTimeRuntime.RunSafely("attach the campaign clock",
                () => BeatTimeRuntime.CampaignFlowActivated(__instance, addedToHierarchy));
        }
    }

    [HarmonyPatch(typeof(CampaignFlowCoordinator), "DidDeactivate")]
    internal static class CampaignFlowDeactivatedPatch
    {
        private static void Postfix(CampaignFlowCoordinator __instance, bool removedFromHierarchy)
        {
            BeatTimeRuntime.RunSafely("hide the campaign clock",
                () => BeatTimeRuntime.SelectionFlowDeactivated(__instance, removedFromHierarchy));
        }
    }

    [HarmonyPatch(typeof(CampaignFlowCoordinator), "TopViewControllerWillChange")]
    internal static class CampaignFlowViewChangedPatch
    {
        private static void Postfix(CampaignFlowCoordinator __instance, ViewController newViewController)
        {
            BeatTimeRuntime.RunSafely("update campaign clock visibility",
                () => BeatTimeRuntime.CampaignTopViewWillChange(__instance, newViewController));
        }
    }

    [HarmonyPatch(typeof(MissionSelectionNavigationController), "DidActivate")]
    internal static class CampaignNavigationActivatedPatch
    {
        private static void Postfix(MissionSelectionNavigationController __instance)
        {
            BeatTimeRuntime.RunSafely("show the campaign clock",
                () => BeatTimeRuntime.SelectionNavigationActivated(__instance));
        }
    }

    [HarmonyPatch(typeof(MissionSelectionNavigationController), "DidDeactivate")]
    internal static class CampaignNavigationDeactivatedPatch
    {
        private static void Postfix(MissionSelectionNavigationController __instance)
        {
            BeatTimeRuntime.RunSafely("hide the campaign clock",
                () => BeatTimeRuntime.SelectionNavigationDeactivated(__instance));
        }
    }

    [HarmonyPatch(typeof(ResultsViewController), "DidActivate")]
    internal static class ResultsActivatedPatch
    {
        private static void Postfix(ResultsViewController __instance)
        {
            BeatTimeRuntime.RunSafely("attach the results clock",
                () => BeatTimeRuntime.ResultsActivated(
                    __instance, typeof(ResultsViewController), "_continueButton"));
        }
    }

    [HarmonyPatch(typeof(ResultsViewController), "DidDeactivate")]
    internal static class ResultsDeactivatedPatch
    {
        private static void Postfix(ResultsViewController __instance)
        {
            BeatTimeRuntime.ResultsDeactivated(__instance);
        }
    }

    [HarmonyPatch(typeof(MissionResultsViewController), "DidActivate")]
    internal static class MissionResultsActivatedPatch
    {
        private static void Postfix(MissionResultsViewController __instance)
        {
            BeatTimeRuntime.RunSafely("attach the Campaign results clock",
                () => BeatTimeRuntime.ResultsActivated(
                    __instance, typeof(MissionResultsViewController), "_continueButton"));
        }
    }

    [HarmonyPatch(typeof(MissionResultsViewController), "DidDeactivate")]
    internal static class MissionResultsDeactivatedPatch
    {
        private static void Postfix(MissionResultsViewController __instance)
        {
            BeatTimeRuntime.ResultsDeactivated(__instance);
        }
    }

    [HarmonyPatch(typeof(MultiplayerResultsViewController), "DidActivate")]
    internal static class MultiplayerResultsActivatedPatch
    {
        private static void Postfix(MultiplayerResultsViewController __instance)
        {
            BeatTimeRuntime.RunSafely("attach the online results clock",
                () => BeatTimeRuntime.ResultsActivated(
                    __instance, typeof(MultiplayerResultsViewController), "_backToMenuButton"));
        }
    }

    [HarmonyPatch(typeof(MultiplayerResultsViewController), "DidDeactivate")]
    internal static class MultiplayerResultsDeactivatedPatch
    {
        private static void Postfix(MultiplayerResultsViewController __instance)
        {
            BeatTimeRuntime.ResultsDeactivated(__instance);
        }
    }

    [HarmonyPatch(typeof(PauseMenuManager), nameof(PauseMenuManager.ShowMenu))]
    internal static class PauseMenuShownPatch
    {
        private static void Postfix(PauseMenuManager __instance)
        {
            BeatTimeRuntime.RunSafely("attach the pause clock",
                () => BeatTimeRuntime.PauseMenuShown(__instance));
        }
    }

    [HarmonyPatch(typeof(PauseMenuManager), nameof(PauseMenuManager.StartResumeAnimation))]
    [HarmonyPatch(typeof(PauseMenuManager), "MenuButtonPressed")]
    [HarmonyPatch(typeof(PauseMenuManager), "RestartButtonPressed")]
    [HarmonyPatch(typeof(PauseMenuManager), "OnDestroy")]
    internal static class PauseMenuHiddenPatch
    {
        private static void Prefix(PauseMenuManager __instance)
        {
            BeatTimeRuntime.PauseMenuHidden(__instance);
        }
    }
}

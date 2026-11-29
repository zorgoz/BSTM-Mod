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
}

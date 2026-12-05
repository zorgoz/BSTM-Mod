using System;
using System.Globalization;

namespace BeatTime
{
    internal enum BeatTimeSelectionFlow
    {
        Other,
        Solo,
        Party,
        OnlineLevelSelection,
        OnlineLobby,
        Campaign,
        Results,
        Paused
    }

    internal static class BeatTimeSelectionPolicy
    {
        internal static bool ShouldDisplay(BeatTimeSelectionFlow flow, bool flowActive, bool isSelectionRoot)
        {
            return flow != BeatTimeSelectionFlow.Other && flowActive && isSelectionRoot;
        }

        internal static string FormatClock(DateTime time)
        {
            return time.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        }
    }
}

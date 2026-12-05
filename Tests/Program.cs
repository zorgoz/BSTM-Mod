using System;
using BeatTime;

internal static class Program
{
    private static int Main()
    {
        Check("Solo root displays the clock",
            BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Solo, true, true));
        Check("Party root displays the clock",
            BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Party, true, true));
        Check("online level selection root displays the clock",
            BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.OnlineLevelSelection, true, true));
        Check("online lobby displays the clock",
            BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.OnlineLobby, true, true));
        Check("campaign root displays the clock",
            BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Campaign, true, true));
        Check("completed-song results display the clock",
            BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Results, true, true));
        Check("paused gameplay displays the clock",
            BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Paused, true, true));
        Check("campaign root does not display the clock",
            !BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Other, true, true));
        Check("subviews do not display the clock",
            !BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Solo, true, false));
        Check("inactive flows do not display the clock",
            !BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Party, false, true));
        Check("campaign subviews do not display the clock",
            !BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Campaign, true, false));
        Check("inactive results do not display the clock",
            !BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Results, false, true));
        Check("unpaused gameplay does not display the clock",
            !BeatTimeSelectionPolicy.ShouldDisplay(BeatTimeSelectionFlow.Paused, false, true));
        Check("clock uses a 24-hour digital format",
            BeatTimeSelectionPolicy.FormatClock(new DateTime(2026, 1, 2, 5, 4, 3)) == "05:04:03");
        Check("clock includes seconds",
            BeatTimeSelectionPolicy.FormatClock(new DateTime(2026, 1, 2, 23, 59, 58)) == "23:59:58");

        Console.WriteLine("BeatTime visibility regressions passed.");
        return 0;
    }

    private static void Check(string name, bool condition)
    {
        if (!condition)
            throw new InvalidOperationException(name);
    }
}

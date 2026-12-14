using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>
    /// A party of three slots from a roster of six, everyone standing unless a test says otherwise, and the reserve's five
    /// places: places 0 to 2 the slots, 3 to 7 the reserve's.
    /// </summary>
    internal static class Selections
    {
        internal const int RESERVE_PLACES = 5;

        internal const int FIRST_RESERVE_PLACE = 3;

        internal static readonly int[] Standing = { 10, 10, 10, 10, 10, 10 };

        /// <summary>A party of <paramref name="slots" />, those of the roster's six in <paramref name="joined" /> joined.</summary>
        internal static FakeParty Party(int[] slots, bool[] joined) => new FakeParty(slots, joined);

        internal static PartySelection Make(FakeParty party) => Make(party, Standing);

        internal static PartySelection Make(FakeParty party, int[] hitPoints) => new PartySelection(party, new FakeHitPoints(hitPoints), RESERVE_PLACES);

        /// <summary>Everyone of a roster of six joined.</summary>
        internal static bool[] AllJoined() => new[] { true, true, true, true, true, true };
    }
}

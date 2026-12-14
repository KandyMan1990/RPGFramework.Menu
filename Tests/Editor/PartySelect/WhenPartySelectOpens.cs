using NUnit.Framework;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The party records 4 and 1 with slot 2 empty, and records 0, 3 and 5 joined outside it, record 2 not joined.</summary>
    internal sealed class WhenPartySelectOpens
    {
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            bool[] joined = { true, true, false, true, true, true };

            m_Selection = Selections.Make(Selections.Party(new[] { 4, 1, -1 }, joined));
        }

        [Test]
        public void ThenThePartyComesFirst()
        {
            Assert.AreEqual(new[] { 4, 1, -1 }, RecordsFrom(0, 3));
        }

        [Test]
        public void ThenTheReserveFollowsInRosterOrder()
        {
            Assert.AreEqual(new[] { 0, 3, 5 }, RecordsFrom(Selections.FIRST_RESERVE_PLACE, 3));
        }

        [Test]
        public void ThenTheReservesOtherPlacesAreEmpty()
        {
            Assert.AreEqual(new[] { -1, -1 }, RecordsFrom(Selections.FIRST_RESERVE_PLACE + 3, 2));
        }

        [Test]
        public void ThenNothingIsPicked()
        {
            Assert.AreEqual(-1, m_Selection.Picked);
        }

        private int[] RecordsFrom(int place, int count)
        {
            int[] records = new int[count];

            for (int i = 0; i < count; i++)
            {
                records[i] = m_Selection.RecordAt(place + i);
            }

            return records;
        }

    }
}

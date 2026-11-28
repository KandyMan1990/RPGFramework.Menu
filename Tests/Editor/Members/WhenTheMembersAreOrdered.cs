using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>
    /// A party of three holding records 2, nothing and 0, in a roster of five where records 1 and 4 have also joined
    /// and record 3 has not: ordered with the reserve and without it.
    /// </summary>
    internal sealed class WhenTheMembersAreOrdered
    {
        private MemberOrder m_Party;
        private MemberOrder m_WithReserve;

        [SetUp]
        public void SetUp()
        {
            FakeParty party = new FakeParty(new[] { 2, -1, 0 }, new[] { true, true, true, false, true });

            m_Party       = new MemberOrder(party, false);
            m_WithReserve = new MemberOrder(party, true);
        }

        [Test]
        public void ThenThePartyComesInSlotOrderWithoutItsEmptySlot()
        {
            CollectionAssert.AreEqual(new[] { 2, 0 }, RecordsOf(m_Party));
        }

        [Test]
        public void ThenTheReserveFollowsInRosterOrderWithoutWhoHasNotJoined()
        {
            CollectionAssert.AreEqual(new[] { 2, 0, 1, 4 }, RecordsOf(m_WithReserve));
        }

        [Test]
        public void ThenNextWrapsToTheFirst()
        {
            Assert.AreEqual(0, m_WithReserve.Next(3));
        }

        [Test]
        public void ThenPreviousWrapsToTheLast()
        {
            Assert.AreEqual(3, m_WithReserve.Previous(0));
        }

        [Test]
        public void ThenAChosenRecordIsFoundInItsPlace()
        {
            Assert.AreEqual(2, m_WithReserve.PlaceOf(1));
        }

        [Test]
        public void ThenARecordOutsideTheOrderIsNotFound()
        {
            Assert.AreEqual(-1, m_Party.PlaceOf(1));
        }

        private static int[] RecordsOf(MemberOrder order)
        {
            int[] records = new int[order.Count];

            for (int i = 0; i < records.Length; i++)
            {
                records[i] = order.RecordAt(i);
            }

            return records;
        }
    }
}

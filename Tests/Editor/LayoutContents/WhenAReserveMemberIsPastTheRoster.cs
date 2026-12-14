using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The reserve's places 6 and 7 of a roster of eight, which can leave seven out of the party.</summary>
    internal sealed class WhenAReserveMemberIsPastTheRoster
    {
        private NamesToCheck m_Names;
        private List<string> m_Last;
        private List<string> m_Past;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            m_Last = m_Names.CheckMembers(new PartyMember { Place = 6, Reserve = true });
            m_Past = m_Names.CheckMembers(new PartyMember { Place = 7, Reserve = true });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheLastItCouldLeaveOutIsAllowed()
        {
            Assert.IsEmpty(m_Last, string.Join("; ", m_Last));
        }

        [Test]
        public void ThenOnePastItIsReported()
        {
            Assert.AreEqual(1, m_Past.Count, string.Join("; ", m_Past));
            StringAssert.Contains("a reserve PartyMember shows place 7, past the 7 the map's Roster could leave out of the party", m_Past[0]);
        }
    }
}

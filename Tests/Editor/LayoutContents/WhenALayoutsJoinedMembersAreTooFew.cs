using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Two members who have joined shown, of a roster of eight, and a layout of party slots alone.</summary>
    internal sealed class WhenALayoutsJoinedMembersAreTooFew
    {
        private NamesToCheck m_Names;
        private List<string> m_TooFew;
        private List<string> m_SlotsAlone;

        [SetUp]
        public void SetUp()
        {
            m_Names      = new NamesToCheck();
            m_TooFew     = m_Names.CheckJoinedCount(new PartyMember { Place = 0, Joined = true }, new PartyMember { Place = 1, Joined = true });
            m_SlotsAlone = m_Names.CheckJoinedCount(new PartyMember { Place = 0 }, new PartyMember { Place = 1 });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheCountIsReported()
        {
            Assert.AreEqual(1, m_TooFew.Count, string.Join("; ", m_TooFew));
            StringAssert.Contains("it shows 2 joined PartyMembers, fewer than the 8 records of the map's Roster", m_TooFew[0]);
        }

        [Test]
        public void ThenPartySlotsAreNotCounted()
        {
            Assert.IsEmpty(m_SlotsAlone, string.Join("; ", m_SlotsAlone));
        }
    }
}

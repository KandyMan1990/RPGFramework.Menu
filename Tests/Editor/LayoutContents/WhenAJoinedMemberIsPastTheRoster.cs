using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The last of a roster of eight who have joined, and a ninth, which it cannot hold.</summary>
    internal sealed class WhenAJoinedMemberIsPastTheRoster
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckMembers(new PartyMember { Place = 7, Joined = true }, new PartyMember { Place = 8, Joined = true });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenOnlyThePlacePastTheRosterIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count, string.Join("; ", m_Problems));
            StringAssert.Contains("a joined PartyMember shows place 8, past the 8 records of the map's Roster", m_Problems[0]);
        }
    }
}

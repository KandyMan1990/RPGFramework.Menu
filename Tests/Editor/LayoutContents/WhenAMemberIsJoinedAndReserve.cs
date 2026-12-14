using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A party member counting both everyone who has joined and those outside the party.</summary>
    internal sealed class WhenAMemberIsJoinedAndReserve
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            m_Problems = m_Names.CheckMembers(new PartyMember { Place = 0, Joined = true, Reserve = true });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count, string.Join("; ", m_Problems));
            StringAssert.Contains("a PartyMember is both joined and reserve", m_Problems[0]);
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A number a change would make in the leader's slot of a menu other than the Shop menu, which shows none there.</summary>
    internal sealed class WhenANumberChangeIsOutsideAChosenMember
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            PartyMember leader = new PartyMember { Place = 0 };

            leader.Add(new PartyMemberNumberChange { Field = "Level" });

            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckMembers(leader);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("a PartyMemberNumberChange is not inside a ChosenMember", m_Problems[0]);
        }
    }
}

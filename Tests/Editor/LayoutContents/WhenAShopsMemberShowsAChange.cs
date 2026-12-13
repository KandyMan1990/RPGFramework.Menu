using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A number a change would make in a party member of the Shop menu's, which tries a piece on each of them.</summary>
    internal sealed class WhenAShopsMemberShowsAChange
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            PartyMember leader = new PartyMember { Place = 0 };

            leader.Add(new PartyMemberNumberChange { Field = CoreVariables.ROSTER_JOINED });

            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckMembersIn(MenuIds.SHOP, leader);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenNothingIsReported()
        {
            Assert.IsEmpty(m_Problems, string.Join("; ", m_Problems));
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The member a menu shows, holding the roster's own field as a number, their name and their portrait.</summary>
    internal sealed class WhenAChosenMemberShowsWhatTheMapHolds
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            ChosenMember member = new ChosenMember();

            member.Add(new PartyMemberNumber { Field = CoreVariables.ROSTER_JOINED });
            member.Add(new PartyMemberName());
            member.Add(new PartyMemberPortrait());

            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckMembers(member);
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

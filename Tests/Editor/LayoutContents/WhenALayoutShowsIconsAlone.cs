using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A member's statuses shown without a sheet for their names, in a project whose Poison has no icon.</summary>
    internal sealed class WhenALayoutShowsIconsAlone
    {
        private const string POISON = "Poison";

        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck(new[] { POISON });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheStatusWithoutOneIsReported()
        {
            List<string> problems = m_Names.CheckMembers(MemberShowing(null));

            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
            StringAssert.Contains(POISON, problems[0]);
        }

        [Test]
        public void ThenNamesBesideThemAreFine()
        {
            Assert.IsEmpty(m_Names.CheckMembers(MemberShowing("Statuses")));
        }

        private static PartyMember MemberShowing(string sheet)
        {
            PartyMember member = new PartyMember { Place = 0 };

            member.Add(new PartyMemberStatuses { Sheet = sheet });

            return member;
        }
    }
}

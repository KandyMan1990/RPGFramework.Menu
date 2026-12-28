using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Money beside the pages, a page inside another, and one member in two places of a page.</summary>
    internal sealed class WhenASpoilsLayoutsPagesAreMisplaced
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            SpoilsPage page = new SpoilsPage();

            page.Add(new SpoilsPage());
            page.Add(new PartyMember { Place = 0 });
            page.Add(new PartyMember { Place = 1 });
            page.Add(new PartyMember { Place = 0 });

            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckSpoils(MenuIds.SPOILS, new SpoilsMoney(), page, new MenuNotice());
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheMoneyIsReported()
        {
            StringAssert.Contains("a SpoilsMoney is outside a SpoilsPage", m_Problems[0]);
        }

        [Test]
        public void ThenTheInnerPageIsReported()
        {
            StringAssert.Contains("a SpoilsPage is inside another", m_Problems[1]);
        }

        [Test]
        public void ThenTheMemberShownTwiceIsReportedOnce()
        {
            Assert.AreEqual(3, m_Problems.Count);
            StringAssert.Contains("page 1 shows the PartyMember in place 0 twice", m_Problems[2]);
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    internal sealed class WhenASpoilsLayoutIsEmpty
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckSpoils(MenuIds.SPOILS);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItsPagesAreMissed()
        {
            StringAssert.Contains("it has no SpoilsPage", m_Problems[0]);
        }

        [Test]
        public void ThenItsNoticeIsMissed()
        {
            StringAssert.Contains("it has no MenuNotice", m_Problems[1]);
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Codex menu's page, the line that plays an entry's tutorial a key its sheet has not recorded.</summary>
    internal sealed class WhenACodexTextsTutorialLineIsNoSheetsKey
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckCodexText(new CodexText { Help = NamesToCheck.HELP, ShowMeHow = "PartyMenu/ShowMeHow" });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheKeyIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Codex: its CodexText has the show-me-how key PartyMenu/ShowMeHow, which no sheet holds", m_Problems[0]);
        }
    }
}

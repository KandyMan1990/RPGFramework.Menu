using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Codex menu's entries listing the Bestiary, which the codex declares, and Cards, which it does not.</summary>
    internal sealed class WhenACodexEntryNamesAnUndeclaredCategory
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.CODEX,
                                              new CodexMenuEntry { name = "Bestiary", Category = NamesToCheck.BESTIARY },
                                              new CodexMenuEntry { name = "Cards", Category    = "Cards" });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenOnlyTheUndeclaredOneIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("the entry 'Cards' names the category 'Cards', which the Codex Database does not declare", m_Problems[0]);
        }
    }
}

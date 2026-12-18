using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Codex menu's page, its help a key its sheet holds.</summary>
    internal sealed class WhenACodexTextsHelpIsInItsSheet
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckCodexText(new CodexText { Help = NamesToCheck.HELP });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenNothingIsReported()
        {
            CollectionAssert.IsEmpty(m_Problems);
        }
    }
}

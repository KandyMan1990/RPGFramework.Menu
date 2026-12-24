using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// An entry of the party menu opening the Codex, which may be opened on one of its entries or on nothing, as here.
    /// </summary>
    internal sealed class WhenAPlainEntryOpensTheCodex
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.PARTY, new MenuEntry { name = "CodexBtn", Opens = MenuIds.CODEX });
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

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Item menu's Use naming <c>Recovery</c> in its kinds and <c>Key</c> in its except-kinds.</summary>
    internal sealed class WhenAnItemEntryNamesKindsAndExceptKinds
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.ITEM, new ItemMenuEntry
            {
                name        = "Use",
                Command     = nameof(IItemMenu.Use),
                Kinds       = new[] { NamesToCheck.RECOVERY },
                ExceptKinds = new[] { NamesToCheck.KEY }
            });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenOnlyItsKindsAreSaidToBeListed()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("the entry 'Use' names both kinds and except-kinds: it lists only its kinds, and except-kinds is ignored", m_Problems[0]);
        }
    }
}

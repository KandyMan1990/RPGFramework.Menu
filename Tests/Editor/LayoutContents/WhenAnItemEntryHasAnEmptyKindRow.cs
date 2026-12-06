using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// The Item menu's Use leaving out <c>Key</c> and an empty name, as a row of the UI Builder's list left at None writes:
    /// <c>except-kinds="Key,"</c>.
    /// </summary>
    internal sealed class WhenAnItemEntryHasAnEmptyKindRow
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
                ExceptKinds = new[] { NamesToCheck.KEY, string.Empty }
            });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheEmptyRowIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("the entry 'Use' has an empty name in its except-kinds, a row left at None", m_Problems[0]);
        }
    }
}

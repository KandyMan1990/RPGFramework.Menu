using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Item menu's Key Items listing <c>Gem</c>, which the item database does not declare.</summary>
    internal sealed class WhenAnItemEntryNamesAnUndeclaredKind
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.ITEM, new ItemMenuEntry
            {
                name    = "KeyItems",
                Command = nameof(IItemMenu.Use),
                Kinds   = new[] { NamesToCheck.KEY, "Gem" }
            });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheKindIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("the entry 'KeyItems' names the kind 'Gem' in its kinds, which the item database does not declare", m_Problems[0]);
        }
    }
}

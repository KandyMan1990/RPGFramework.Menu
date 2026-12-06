using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// The Item menu as the test project lays it out: Use leaving out <c>Key</c>, Key Items listing only <c>Key</c>, and
    /// Use as a plain entry beside them, listing every slot.
    /// </summary>
    internal sealed class WhenItemEntriesNameDeclaredKinds
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.ITEM,
                                              new ItemMenuEntry
                                              {
                                                  name        = "Use",
                                                  Command     = nameof(IItemMenu.Use),
                                                  ExceptKinds = new[] { NamesToCheck.KEY }
                                              },
                                              new ItemMenuEntry
                                              {
                                                  name    = "KeyItems",
                                                  Command = nameof(IItemMenu.Use),
                                                  Kinds   = new[] { NamesToCheck.KEY, NamesToCheck.RECOVERY }
                                              },
                                              new MenuEntry { name = "All", Command = nameof(IItemMenu.Use) });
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

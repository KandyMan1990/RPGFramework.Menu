using System;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Entries
{
    internal sealed class WhenTheItemMenusCommandsAreDeclared
    {
        private DeclaredMenuCommand[] m_Commands;

        [SetUp]
        public void SetUp()
        {
            m_Commands = DeclaredMenuCommands.FindAll();
        }

        [Test]
        public void ThenUseIsOfferedAsTheItemMenus()
        {
            Assert.IsTrue(Array.Exists(m_Commands, command => command.Name == nameof(IItemMenu.Use) && command.Menu == MenuIds.ITEM));
        }

        [Test]
        public void ThenRearrangeIsOfferedAsTheItemMenus()
        {
            Assert.IsTrue(Array.Exists(m_Commands, command => command.Name == nameof(IItemMenu.Rearrange) && command.Menu == MenuIds.ITEM));
        }

        [Test]
        public void ThenSortIsOfferedAsTheItemMenus()
        {
            Assert.IsTrue(Array.Exists(m_Commands, command => command.Name == nameof(IItemMenu.Sort) && command.Menu == MenuIds.ITEM));
        }
    }
}

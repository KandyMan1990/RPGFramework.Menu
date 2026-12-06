using System;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Entries
{
    internal sealed class WhenTheTitlesCommandsAreDeclared
    {
        private DeclaredMenuCommand[] m_Commands;

        [SetUp]
        public void SetUp()
        {
            m_Commands = DeclaredMenuCommands.FindAll();
        }

        [Test]
        public void ThenNewGameIsOfferedAsTheTitles()
        {
            Assert.IsTrue(Array.Exists(m_Commands, command => command.Name == nameof(IBeginMenu.NewGame) && command.Menu == MenuIds.BEGIN));
        }

        [Test]
        public void ThenQuitIsOfferedAsTheTitles()
        {
            Assert.IsTrue(Array.Exists(m_Commands, command => command.Name == nameof(IBeginMenu.Quit) && command.Menu == MenuIds.BEGIN));
        }
    }
}

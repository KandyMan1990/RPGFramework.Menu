using NUnit.Framework;
using RPGFramework.Hashing;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Entries
{
    internal sealed class WhenAnEntryNamesACommand
    {
        private MenuChoice m_Choice;

        [SetUp]
        public void SetUp()
        {
            m_Choice = new MenuEntry { Command = nameof(IBeginMenu.NewGame) }.ToChoice();
        }

        [Test]
        public void ThenItRunsTheCommandItNames()
        {
            Assert.AreEqual(Fnv1a64.Hash(nameof(IBeginMenu.NewGame)), m_Choice.Command);
        }

        [Test]
        public void ThenItOpensNoMenu()
        {
            Assert.AreEqual(0UL, m_Choice.Opens);
        }
    }
}

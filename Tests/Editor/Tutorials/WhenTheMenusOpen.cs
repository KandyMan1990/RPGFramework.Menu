using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>The menus open over whatever was there, on the party menu, by a change that is Core's.</summary>
    internal sealed class WhenTheMenusOpen
    {
        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame();

            m_Game.OpenThePartyMenu();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenTheyLeaveCoveringTheScreenToCore()
        {
            Assert.AreEqual(0, m_Game.Transitions.Covers);
        }

        [Test]
        public void ThenAMenuOpenedFromTheirFirstCoversTheScreen()
        {
            m_Game.Menus.PushMenu(MenuIds.Item);

            Assert.AreEqual(1, m_Game.Transitions.Covers);
        }
    }
}

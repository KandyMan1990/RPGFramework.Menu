using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Started from the party menu with a member chosen, its last press closing the menu it opened.</summary>
    internal sealed class WhenATutorialBacksOut
    {
        private const int MEMBER = 3;

        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Press(CoreActions.Cancel, 1));

            m_Game.PlayFromThePartyMenu(MEMBER);
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenThePlaythroughIsPutBackBetweenTheTwoMenus()
        {
            string[] expected = { "aside for a save of 3", "Item opens", "0.5 seconds", "Item Cancel", "Item closes", "put back", "Party is back" };

            CollectionAssert.AreEqual(expected, m_Game.Log);
        }

        [Test]
        public void ThenTheScreenChangesOnceInAndOnceOut()
        {
            Assert.AreEqual(2, m_Game.Transitions.Reveals);
        }

        [Test]
        public void ThenTheMenusArgumentIsAsItWas()
        {
            Assert.AreEqual(MenuIds.Tutorial, m_Game.Args.MenuId);
        }

        [Test]
        public void ThenTheMemberChosenIsAsTheyWere()
        {
            Assert.AreEqual(MEMBER, m_Game.ChosenMember.Record);
        }

        [Test]
        public void ThenTheMenuThatStartedItHasInput()
        {
            Assert.IsTrue(m_Game.Party.HasInput);
        }
    }
}

using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials
{
    internal sealed class WhenATutorialOverAFieldBacksOut
    {
        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Press(CoreActions.Cancel, 1));

            m_Game.Play();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenTheMenusClose()
        {
            Assert.AreEqual(MenuOutcomes.CLOSED, m_Game.Outcome);
        }

        [Test]
        public void ThenThePlaythroughIsPutBack()
        {
            CollectionAssert.Contains(m_Game.Log, "put back");
        }
    }
}

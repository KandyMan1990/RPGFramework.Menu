using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.Tests.Tutorials.Fakes;
using RPGFramework.Menu.Tutorials;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Its author has it go straight to its third step, a press, past words and a wait.</summary>
    internal sealed class WhenATutorialIsPlayedToAStep
    {
        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(new FakeRehearsal(2),
                                      TutorialStep.Words(5, Vector2Int.zero, default),
                                      TutorialStep.Wait(2f),
                                      TutorialStep.Press(MenuActions.NextMember, 1),
                                      TutorialStep.Words(6, Vector2Int.zero, default),
                                      TutorialStep.Press(CoreActions.Cancel, 1));

            m_Game.Play();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenItStopsThereWithoutTheWordsOrTheWaitsBefore()
        {
            CollectionAssert.AreEqual(new[] { "aside for a save of 3", "Item opens", "0 seconds", "0.5 seconds", "Item NextMember" }, m_Game.Log);
        }

        [Test]
        public void ThenConfirmGoesOnAsItWouldInTheGame()
        {
            m_Game.PressConfirm();

            CollectionAssert.AreEqual(new[] { "0.5 seconds", "words 6" }, m_Game.Log.GetRange(5, m_Game.Log.Count - 5));
        }
    }
}

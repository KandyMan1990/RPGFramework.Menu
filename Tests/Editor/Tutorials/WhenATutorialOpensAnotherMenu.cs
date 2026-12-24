using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Hashing;
using RPGFramework.Menu.Tutorials;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Its press opens a menu while the screen is still going out, with a press of Right to follow.</summary>
    internal sealed class WhenATutorialOpensAnotherMenu
    {
        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Words(1, Vector2Int.zero, default),
                                      TutorialStep.Press(CoreActions.Confirm, 1),
                                      TutorialStep.Press(Fnv1a64.Hash(TutorialButtons.RIGHT), 1),
                                      TutorialStep.Words(2, Vector2Int.zero, default));

            m_Game.Play();
            m_Game.Log.Clear();
            m_Game.Transitions.Hold();
            m_Game.PressConfirm();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenNothingIsPressedUntilItIsOpen()
        {
            CollectionAssert.AreEqual(new[] { "words close", "0.5 seconds", "Item Confirm" }, m_Game.Log);
        }

        [Test]
        public void ThenTheNextPressIsThatMenus()
        {
            m_Game.Log.Clear();
            m_Game.Transitions.LetGo();

            CollectionAssert.AreEqual(new[] { "Equip opens", "0.5 seconds", "Equip Right", "0.5 seconds", "words 2" }, m_Game.Log);
        }
    }
}

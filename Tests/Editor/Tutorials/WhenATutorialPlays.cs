using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Every kind of step taken, up to words the player has yet to read.</summary>
    internal sealed class WhenATutorialPlays
    {
        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.GoTo(7),
                                      TutorialStep.Press(Fnv1a64.Hash(TutorialButtons.RIGHT), 2),
                                      TutorialStep.Press(MenuActions.NextMember, 1),
                                      TutorialStep.Wait(2f),
                                      TutorialStep.Press(CoreActions.Confirm, 1),
                                      TutorialStep.Words(5, Vector2Int.zero, default),
                                      TutorialStep.Press(CoreActions.Cancel, 2));

            m_Game.Item.SetWay(NavigationMoveEvent.Direction.Down, NavigationMoveEvent.Direction.Left);
            m_Game.Play();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenItsStepsAreTakenInOrderEachPressAfterItsPause()
        {
            string[] expected =
            {
                "aside for a save of 3",
                "Item opens",
                "0.5 seconds", "Item Down",
                "0.5 seconds", "Item Left",
                "0.5 seconds", "Item Right",
                "0.5 seconds", "Item Right",
                "0.5 seconds", "Item NextMember",
                "2 seconds",
                "0.5 seconds", "Item Confirm",
                "Equip opens",
                "0.5 seconds", "words 5"
            };

            CollectionAssert.AreEqual(expected, m_Game.Log);
        }

        [Test]
        public void ThenTheMenuIsTheOneItNames()
        {
            Assert.AreEqual(MenuIds.Item, m_Game.Args.MenuId);
        }

        [Test]
        public void ThenTheMenuIsOpenedOnWhatItSays()
        {
            Assert.AreEqual(TutorialGame.ARGUMENT, m_Game.Args.Argument);
        }

        [Test]
        public void ThenItsWordsNeedItsSheets()
        {
            CollectionAssert.AreEqual(new[] { Fnv1a64.Hash(TutorialGame.SHEET) }, m_Game.Sheets);
        }

        [Test]
        public void ThenTheMenuOnTopHasNoInputBetweenItsPresses()
        {
            Assert.IsFalse(m_Game.Equip.HasInput);
        }

        [Test]
        public void ThenThePlayersPressDoesNotReachTheMenu()
        {
            int before = m_Game.Log.Count;

            m_Game.Press(MenuActions.NextMember);

            Assert.AreEqual(before, m_Game.Log.Count);
        }

        [Test]
        public void ThenThePlayersConfirmReadsOn()
        {
            m_Game.PressConfirm();

            CollectionAssert.IsSubsetOf(new[] { "words close", "Equip Cancel" }, m_Game.Log);
        }
    }
}

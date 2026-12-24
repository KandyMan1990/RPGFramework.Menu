using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Started from the party menu, two menus in and speaking, with steps left.</summary>
    internal sealed class WhenThePlayerCancelsATutorial
    {
        private const int MEMBER = 3;

        private TutorialGame m_Game;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Press(CoreActions.Confirm, 1),
                                      TutorialStep.Words(5, Vector2Int.zero, default),
                                      TutorialStep.Press(CoreActions.Cancel, 2));

            m_Game.PlayFromThePartyMenu(MEMBER);
            m_Game.Log.Clear();
            m_Game.PressCancel();

            yield return TutorialGame.WaitUntil(() => m_Game.Party.HasInput);
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenEveryMenuItOpenedAndItsWordsCloseBeforeThePlaythroughIsPutBack()
        {
            CollectionAssert.AreEqual(new[] { "Equip closes", "Item closes", "words close", "put back", "Party is back" }, m_Game.Log);
        }

        [Test]
        public void ThenTheyCloseInOneChange()
        {
            // The one in, the Equip menu opening, and the one out.
            Assert.AreEqual(3, m_Game.Transitions.Reveals);
        }

        [Test]
        public void ThenTheMemberChosenIsAsTheyWere()
        {
            Assert.AreEqual(MEMBER, m_Game.ChosenMember.Record);
        }

        [Test]
        public void ThenTheStepsLeftAreNotTaken()
        {
            CollectionAssert.DoesNotContain(m_Game.Log, "Equip Cancel");
        }
    }
}

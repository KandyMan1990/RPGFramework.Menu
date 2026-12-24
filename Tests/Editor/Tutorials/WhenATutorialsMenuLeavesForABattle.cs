using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Its press of Confirm uses something that starts a battle.</summary>
    internal sealed class WhenATutorialsMenuLeavesForABattle
    {
        private const string ERROR = "at step 1 of 2, ended before its last press";

        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Press(CoreActions.Confirm, 1),
                                      TutorialStep.Press(CoreActions.Cancel, 1));

            m_Game.Item.Confirmed = () => m_Game.Menus.LeaveUncovered(MenuOutcomes.START_BATTLE).FireAndForget();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenThereIsNoBattle()
        {
            LogAssert.Expect(LogType.Error, new Regex(ERROR));

            m_Game.Play();

            Assert.AreEqual(MenuOutcomes.CLOSED, m_Game.Outcome);
        }

        [Test]
        public void ThenThePlaythroughIsPutBack()
        {
            LogAssert.Expect(LogType.Error, new Regex(ERROR));

            m_Game.Play();

            CollectionAssert.Contains(m_Game.Log, "put back");
        }
    }
}

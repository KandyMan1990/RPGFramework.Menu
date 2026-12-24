using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Two menus in, its last step backing out of only one.</summary>
    internal sealed class WhenATutorialsStepsRunOut
    {
        private const string ERROR = "at step 2 of 2, has no steps left and the menu it opened is still open";

        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Press(CoreActions.Confirm, 1),
                                      TutorialStep.Press(CoreActions.Cancel, 1));
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenTheMenuLeftOpenCloses()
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

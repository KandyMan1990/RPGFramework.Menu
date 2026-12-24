using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Tutorials
{
    internal sealed class WhenATutorialHasStepsLeftAsItsMenuCloses
    {
        private const string ERROR = "at step 1 of 2, ended before its last press";

        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Press(CoreActions.Cancel, 1),
                                      TutorialStep.Press(Fnv1a64.Hash(TutorialButtons.RIGHT), 1));
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenItIsOver()
        {
            LogAssert.Expect(LogType.Error, new Regex(ERROR));

            m_Game.Play();

            Assert.AreEqual(MenuOutcomes.CLOSED, m_Game.Outcome);
        }

        [Test]
        public void ThenItsStepsLeftAreNotTaken()
        {
            LogAssert.Expect(LogType.Error, new Regex(ERROR));

            m_Game.Play();

            CollectionAssert.DoesNotContain(m_Game.Log, "Item Right");
        }
    }
}

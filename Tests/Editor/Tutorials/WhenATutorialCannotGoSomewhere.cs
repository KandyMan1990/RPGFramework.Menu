using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Tutorials
{
    internal sealed class WhenATutorialCannotGoSomewhere
    {
        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.GoTo(7),
                                      TutorialStep.Press(CoreActions.Cancel, 1));

            m_Game.Item.IsReachable = false;
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenItGoesOnToItsNextStep()
        {
            LogAssert.Expect(LogType.Error, new Regex("at step 1 of 2, goes to something no press leads to"));

            m_Game.Play();

            CollectionAssert.Contains(m_Game.Log, "Item Cancel");
        }
    }
}

using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.Tests.Tutorials.Fakes;
using RPGFramework.Menu.Tutorials;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Its author, watching it all, lets go of its second step's words somewhere else.</summary>
    internal sealed class WhenATutorialsWordsAreDragged
    {
        private FakeRehearsal m_Rehearsal;
        private TutorialGame  m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Rehearsal = new FakeRehearsal(-1);
            m_Game      = new TutorialGame(m_Rehearsal,
                                           TutorialStep.Press(MenuActions.NextMember, 1),
                                           TutorialStep.Words(5, Vector2Int.zero, default),
                                           TutorialStep.Press(CoreActions.Cancel, 1));

            m_Game.Play();
            m_Game.DropWords(new Vector2Int(30, 40));
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenThatStepIsTheOneMoved()
        {
            Assert.AreEqual(1, m_Rehearsal.MovedStep);
        }

        [Test]
        public void ThenItIsMovedToWhereTheyWereLeft()
        {
            Assert.AreEqual(new Vector2Int(30, 40), m_Rehearsal.MovedTo);
        }
    }
}

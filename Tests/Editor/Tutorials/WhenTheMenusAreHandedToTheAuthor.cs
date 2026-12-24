using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.Tests.Tutorials.Fakes;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>The steps there are taken at once, a press of its own, and the author given the menus to record the rest.</summary>
    internal sealed class WhenTheMenusAreHandedToTheAuthor
    {
        private FakeRehearsal m_Rehearsal;
        private TutorialGame  m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Rehearsal = new FakeRehearsal(1);
            m_Game      = new TutorialGame(m_Rehearsal, TutorialStep.Press(MenuActions.NextMember, 1));

            m_Game.Play();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenTheMenuOnTopTakesTheirPresses()
        {
            m_Game.Press(MenuActions.NextMember);

            Assert.AreEqual("Item NextMember", m_Game.Log[m_Game.Log.Count - 1]);
        }

        [Test]
        public void ThenOnlyTheirPressesAreRecorded()
        {
            m_Game.Press(MenuActions.NextMember);
            m_Game.PressConfirm();

            CollectionAssert.AreEqual(new[] { MenuActions.NextMember, CoreActions.Confirm }, m_Rehearsal.Pressed);
        }

        [Test]
        public void ThenTheirCancelLeavesTheMenuAndEndsIt()
        {
            m_Game.PressCancel();

            CollectionAssert.IsSubsetOf(new[] { "Item Cancel", "Item closes" }, m_Game.Log);
            Assert.AreNotEqual(0, m_Game.Outcome);
        }
    }
}

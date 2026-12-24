using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>The buttons a tutorial's step can press, listed from what the menus declare they read.</summary>
    internal sealed class WhenTheButtonsToPressAreListed
    {
        private IReadOnlyList<string> m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = TutorialButtonNames.FindInProject();
        }

        [Test]
        public void ThenConfirmIsFirst()
        {
            Assert.AreEqual(CoreActions.CONFIRM, m_Names[0]);
        }

        [Test]
        public void ThenTheDirectionsAreThere()
        {
            CollectionAssert.IsSubsetOf(new[] { "Up", "Down", "Left", "Right" }, m_Names);
        }

        [Test]
        public void ThenOneOnlySomeMenusReadIsThere()
        {
            CollectionAssert.Contains(m_Names, MenuActions.NEXT_MEMBER);
        }

        [Test]
        public void ThenEachIsThereOnce()
        {
            CollectionAssert.AllItemsAreUnique(m_Names);
        }
    }
}

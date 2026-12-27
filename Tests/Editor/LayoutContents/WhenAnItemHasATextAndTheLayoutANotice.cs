using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A project with an item and a spell that say something, and layouts with a notice for each.</summary>
    internal sealed class WhenAnItemHasATextAndTheLayoutANotice
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck(true, true);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheItemMenusLayoutHasNoProblem()
        {
            Assert.IsEmpty(m_Names.CheckNotice(MenuIds.ITEM, new MenuNotice()));
        }

        [Test]
        public void ThenTheMagicMenusHasNone()
        {
            Assert.IsEmpty(m_Names.CheckNotice(MenuIds.MAGIC, new MenuNotice()));
        }
    }
}

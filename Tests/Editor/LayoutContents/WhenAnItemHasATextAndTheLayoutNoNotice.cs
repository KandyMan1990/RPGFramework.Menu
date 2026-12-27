using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A project with an item that says something, and menus with nowhere to say it.</summary>
    internal sealed class WhenAnItemHasATextAndTheLayoutNoNotice
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck(true, false);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheItemMenusLayoutIsReported()
        {
            StringAssert.Contains("it has no MenuNotice, and an item has a text to show in one", m_Names.CheckNotice(MenuIds.ITEM)[0]);
        }

        [Test]
        public void ThenTheMagicMenusIsNot()
        {
            Assert.IsEmpty(m_Names.CheckNotice(MenuIds.MAGIC));
        }

        [Test]
        public void ThenAnotherMenusIsNot()
        {
            Assert.IsEmpty(m_Names.CheckNotice(MenuIds.STATUS));
        }
    }
}

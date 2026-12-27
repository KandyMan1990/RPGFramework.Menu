using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A project with a spell that says something, and menus with nowhere to say it.</summary>
    internal sealed class WhenASpellHasATextAndTheLayoutNoNotice
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck(false, true);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheMagicMenusLayoutIsReported()
        {
            StringAssert.Contains("it has no MenuNotice, and a spell has a text to show in one", m_Names.CheckNotice(MenuIds.MAGIC)[0]);
        }

        [Test]
        public void ThenTheItemMenusIsNot()
        {
            Assert.IsEmpty(m_Names.CheckNotice(MenuIds.ITEM));
        }
    }
}

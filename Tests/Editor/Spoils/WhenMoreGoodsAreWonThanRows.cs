using NUnit.Framework;
using RPGFramework.Menu.Spoils;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>Five kinds of goods on a page listing two at once, a page of points after it.</summary>
    internal sealed class WhenMoreGoodsAreWonThanRows
    {
        private SpoilsPages m_Pages;

        [SetUp]
        public void SetUp()
        {
            m_Pages = new SpoilsPages(new[] { new SpoilsPageContents(2, false, false), new SpoilsPageContents(0, false, false) }, 5);

            m_Pages.Next();
        }

        [Test]
        public void ThenThePageGoesOnToTheNextOfThem()
        {
            Assert.IsTrue(m_Pages.Next());
            Assert.AreEqual(0, m_Pages.Page);
            Assert.AreEqual(2, m_Pages.FirstGoods);
        }

        [Test]
        public void ThenTheNextPageFollowsTheLastOfThem()
        {
            m_Pages.Next();
            m_Pages.Next();

            Assert.AreEqual(4, m_Pages.FirstGoods);

            m_Pages.Next();

            Assert.AreEqual(1, m_Pages.Page);
            Assert.AreEqual(0, m_Pages.FirstGoods);
        }
    }
}

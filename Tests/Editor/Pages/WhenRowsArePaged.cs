using NUnit.Framework;
using RPGFramework.Menu.SubMenus.UI;

namespace RPGFramework.Menu.Tests.Pages
{
    /// <summary>Seven rows, three a page: two whole pages and a last of one row.</summary>
    internal sealed class WhenRowsArePaged
    {
        private RowPages m_Pages;

        [SetUp]
        public void SetUp()
        {
            m_Pages = new RowPages(7, 3);
        }

        [Test]
        public void ThenThereAreThreePages()
        {
            Assert.That(m_Pages.Count, Is.EqualTo(3));
        }

        [Test]
        public void ThenTheLastPageIsPaddedToAWholeOne()
        {
            Assert.That(m_Pages.Padding, Is.EqualTo(2));
        }

        [Test]
        public void ThenRightGoesToTheSamePlaceAPageOn()
        {
            Assert.That(m_Pages.Right(1), Is.EqualTo(4));
        }

        [Test]
        public void ThenLeftGoesToTheSamePlaceAPageBack()
        {
            Assert.That(m_Pages.Left(4), Is.EqualTo(1));
        }

        [Test]
        public void ThenRightFromTheLastPageWrapsToTheFirst()
        {
            Assert.That(m_Pages.Right(6), Is.EqualTo(0));
        }

        [Test]
        public void ThenLeftFromTheFirstPageWrapsToTheLast()
        {
            Assert.That(m_Pages.Left(0), Is.EqualTo(6));
        }

        [Test]
        public void ThenAPlacePastAShorterLastPageGoesToItsLastRow()
        {
            Assert.That(m_Pages.Right(5), Is.EqualTo(6));
        }

        [Test]
        public void ThenUpAndDownWrapWithinAPage()
        {
            Assert.That(m_Pages.Up(3),   Is.EqualTo(5));
            Assert.That(m_Pages.Down(5), Is.EqualTo(3));
        }

        [Test]
        public void ThenARowOnAPageOfItsOwnGoesNowhereUpOrDown()
        {
            Assert.That(m_Pages.Up(6),   Is.EqualTo(6));
            Assert.That(m_Pages.Down(6), Is.EqualTo(6));
        }
    }
}

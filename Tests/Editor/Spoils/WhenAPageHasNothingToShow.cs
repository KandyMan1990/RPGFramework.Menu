using NUnit.Framework;
using RPGFramework.Menu.Spoils;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>Three pages, the second and the third with nothing won on them.</summary>
    internal sealed class WhenAPageHasNothingToShow
    {
        private const int NO_GOODS = 0;

        private static SpoilsPageContents Shown => new SpoilsPageContents(0, false, false);

        [Test]
        public void ThenItIsShownToSaySo()
        {
            SpoilsPages pages = Pages(false);

            pages.Next();

            Assert.IsTrue(pages.Next());
            Assert.AreEqual(1, pages.Page);
            Assert.IsTrue(pages.IsEmpty);
        }

        [Test]
        public void ThenItIsPassedOverWhereItsLayoutSaysSo()
        {
            SpoilsPages pages = Pages(true);

            pages.Next();

            Assert.IsFalse(pages.Next());
            Assert.AreEqual(0, pages.Page);
        }

        [Test]
        public void ThenTheLastIsShownWhereEveryPageWouldBePassedOver()
        {
            SpoilsPageContents empty = new SpoilsPageContents(0, true, true);
            SpoilsPages        pages = new SpoilsPages(new[] { empty, empty }, NO_GOODS);

            Assert.IsTrue(pages.Next());
            Assert.AreEqual(1, pages.Page);
            Assert.IsFalse(pages.Next());
        }

        private static SpoilsPages Pages(bool skippedWhenEmpty)
        {
            SpoilsPageContents empty = new SpoilsPageContents(0, true, skippedWhenEmpty);

            return new SpoilsPages(new[] { Shown, empty, empty }, NO_GOODS);
        }
    }
}

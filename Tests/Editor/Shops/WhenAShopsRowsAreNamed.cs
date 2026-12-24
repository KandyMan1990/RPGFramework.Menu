using System.Collections;
using NUnit.Framework;
using RPGFramework.Hashing;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>A shop's four wares, two to a page, the cursor on the first.</summary>
    internal sealed class WhenAShopsRowsAreNamed
    {
        private const ulong POTION = 1;
        private const ulong SALTS  = 2;
        private const ulong STAFF  = 3;
        private const ulong HORN   = 4;

        private ShopPanel m_Shop;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Shop = new ShopPanel(POTION, SALTS, STAFF, HORN);

            yield return m_Shop.LayOut();

            m_Shop.FocusRow(0);
        }

        [TearDown]
        public void TearDown()
        {
            m_Shop.Close();
        }

        [Test]
        public void ThenARowIsFoundByTheWareItShows()
        {
            Assert.AreEqual(NavigationMoveEvent.Direction.None, StepTowards(POTION));
        }

        [Test]
        public void ThenOneOnTheNextPageIsAPressToTheSide()
        {
            Assert.That(StepTowards(STAFF), Is.EqualTo(NavigationMoveEvent.Direction.Left).Or.EqualTo(NavigationMoveEvent.Direction.Right));
        }

        [Test]
        public void ThenARowShowingAnotherWareIsFoundByThatOne()
        {
            m_Shop.Show(HORN, STAFF, SALTS, POTION);

            Assert.AreEqual(NavigationMoveEvent.Direction.None, StepTowards(HORN));
        }

        [Test]
        public void ThenAWareNoLongerListedIsNotFound()
        {
            m_Shop.Show(POTION, SALTS);

            Assert.IsFalse(m_Shop.UI.TryFindStep(STAFF, out _));
        }

        [Test]
        public void ThenAnEntryIsFoundByItsCommand()
        {
            m_Shop.FocusEntry(0);

            Assert.AreNotEqual(NavigationMoveEvent.Direction.None, StepTowards(Fnv1a64.Hash("Sell")));
        }

        [Test]
        public void ThenNoPressLeadsFromTheCommandsToTheWares()
        {
            m_Shop.FocusEntry(0);

            Assert.IsFalse(m_Shop.UI.TryFindStep(POTION, out _));
        }

        private NavigationMoveEvent.Direction StepTowards(ulong name)
        {
            Assert.IsTrue(m_Shop.UI.TryFindStep(name, out NavigationMoveEvent.Direction direction));

            return direction;
        }
    }
}

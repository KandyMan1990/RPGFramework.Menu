using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>A shop with the cursor on its second ware, its layout's notice shown.</summary>
    internal sealed class WhenAMenuShowsANotice
    {
        private const ulong TEXT    = 1;
        private const ulong POTION  = 1;
        private const ulong SALTS   = 2;
        private const ulong STAFF   = 3;
        private const ulong HORN    = 4;
        private const int   NO_ONE  = -1;

        private ShopPanel     m_Shop;
        private VisualElement m_Ware;
        private int           m_Confirmed;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Shop      = new ShopPanel(POTION, SALTS, STAFF, HORN);
            m_Confirmed = 0;

            yield return m_Shop.LayOut();

            m_Shop.FocusRow(1);

            m_Ware = m_Shop.Focused;

            m_Shop.UI.OnNoticeConfirmed += CountConfirmed;
            m_Shop.UI.ShowNotice(TEXT, NO_ONE, 0, 0);
        }

        [TearDown]
        public void TearDown()
        {
            m_Shop.UI.OnNoticeConfirmed -= CountConfirmed;
            m_Shop.Close();
        }

        [Test]
        public void ThenItTakesTheCursor()
        {
            Assert.AreSame(m_Shop.Notice, m_Shop.Focused);
        }

        [Test]
        public void ThenItIsShown()
        {
            Assert.AreEqual(DisplayStyle.Flex, m_Shop.Notice.style.display.value);
        }

        [Test]
        public void ThenConfirmIsTheNotices()
        {
            using (NavigationSubmitEvent submit = NavigationSubmitEvent.GetPooled())
            {
                submit.target = m_Shop.Focused;
                m_Shop.Focused.SendEvent(submit);
            }

            Assert.AreEqual(1, m_Confirmed);
        }

        [Test]
        public void ThenTheCursorGoesBackToTheWareAsItCloses()
        {
            m_Shop.UI.HideNotice();

            Assert.AreSame(m_Ware, m_Shop.Focused);
        }

        [Test]
        public void ThenItIsHiddenAsItCloses()
        {
            m_Shop.UI.HideNotice();

            Assert.AreEqual(DisplayStyle.None, m_Shop.Notice.style.display.value);
        }

        private void CountConfirmed()
        {
            m_Confirmed++;
        }
    }
}

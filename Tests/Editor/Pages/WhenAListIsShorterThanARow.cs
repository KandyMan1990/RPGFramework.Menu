using NUnit.Framework;
using RPGFramework.Menu.SubMenus.UI;

namespace RPGFramework.Menu.Tests.Pages
{
    internal sealed class WhenAListIsShorterThanARow
    {
        private int m_RowsPerPage;

        [SetUp]
        public void SetUp()
        {
            m_RowsPerPage = RowPages.CountIn(20f, 64f);
        }

        [Test]
        public void ThenAPageIsStillOneRow()
        {
            Assert.That(m_RowsPerPage, Is.EqualTo(1));
        }
    }
}

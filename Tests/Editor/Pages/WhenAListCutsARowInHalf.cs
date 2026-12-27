using NUnit.Framework;
using RPGFramework.Menu.SubMenus.UI;

namespace RPGFramework.Menu.Tests.Pages
{
    /// <summary>A view with room for nine and a half rows.</summary>
    internal sealed class WhenAListCutsARowInHalf
    {
        private int m_RowsPerPage;

        [SetUp]
        public void SetUp()
        {
            m_RowsPerPage = RowPages.CountIn(608f, 64f);
        }

        [Test]
        public void ThenTheRowIsOnTheNextPage()
        {
            Assert.That(m_RowsPerPage, Is.EqualTo(9));
        }
    }
}

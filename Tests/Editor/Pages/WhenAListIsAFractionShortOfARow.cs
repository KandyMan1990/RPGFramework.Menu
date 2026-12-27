using NUnit.Framework;
using RPGFramework.Menu.SubMenus.UI;

namespace RPGFramework.Menu.Tests.Pages
{
    /// <summary>A view made for ten rows, drawn from whole pixels on a small screen: a little less than ten measured.</summary>
    internal sealed class WhenAListIsAFractionShortOfARow
    {
        private int m_RowsPerPage;

        [SetUp]
        public void SetUp()
        {
            m_RowsPerPage = RowPages.CountIn(634f, 64f);
        }

        [Test]
        public void ThenTheRowIsStillShown()
        {
            Assert.That(m_RowsPerPage, Is.EqualTo(10));
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>One size written with no height, among two that are right.</summary>
    internal sealed class WhenAResolutionNamesNoSize
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.CONFIG, new ResolutionEntry { name = "Resolution", Sizes = new[] { "1280x720", "1600", "800x600" } });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReportedAlone()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("the entry 'Resolution' has '1600' in its sizes, which is not a width and a height above zero", m_Problems[0]);
        }
    }
}

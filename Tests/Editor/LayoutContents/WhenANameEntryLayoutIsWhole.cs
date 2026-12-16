using System.Collections.Generic;
using NUnit.Framework;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A page, Confirm, and the longest name a new map's names have the bytes for.</summary>
    internal sealed class WhenANameEntryLayoutIsWhole
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckNameEntry(NameEntryLayout.Page(), NameEntryLayout.Confirm(), NameEntryLayout.Places(9));
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenNothingIsReported()
        {
            Assert.IsEmpty(m_Problems);
        }
    }
}

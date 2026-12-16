using System.Collections.Generic;
using NUnit.Framework;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Name entry's layout with no letters to pick, its names typed.</summary>
    internal sealed class WhenANameEntryLayoutIsOnlyTyped
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckNameEntry(NameEntryLayout.Type(), NameEntryLayout.Confirm(), NameEntryLayout.Places(9));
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

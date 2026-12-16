using System.Collections.Generic;
using NUnit.Framework;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Name entry's layout with no letters to pick and no Type.</summary>
    internal sealed class WhenANameEntryLayoutHasNoPage
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckNameEntry(NameEntryLayout.Confirm(), NameEntryLayout.Places(9));
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count, string.Join("; ", m_Problems));
            StringAssert.Contains("it has no LetterPage", m_Problems[0]);
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A longest name of ten letters, one more than a new map's names have the bytes for.</summary>
    internal sealed class WhenALongestNameDoesNotFit
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckNameEntry(NameEntryLayout.Page(), NameEntryLayout.Confirm(), NameEntryLayout.Places(10));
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
            StringAssert.Contains("does not fit the 27 bytes of the map's ChosenNames", m_Problems[0]);
        }
    }
}

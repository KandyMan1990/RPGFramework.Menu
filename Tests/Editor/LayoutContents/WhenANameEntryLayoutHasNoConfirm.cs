using System.Collections.Generic;
using NUnit.Framework;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Name entry's layout nobody could leave.</summary>
    internal sealed class WhenANameEntryLayoutHasNoConfirm
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckNameEntry(NameEntryLayout.Page(), NameEntryLayout.Places(9));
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
            StringAssert.Contains("no entry names the command Confirm", m_Problems[0]);
        }
    }
}

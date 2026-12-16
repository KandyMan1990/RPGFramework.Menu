using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A page shown by its entry, with no letters to show.</summary>
    internal sealed class WhenALetterPageNamesNoLetters
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckNameEntry(new LetterPage { Command = nameof(INameEntryMenu.ShowPage) }, NameEntryLayout.Confirm());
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
            StringAssert.Contains("names no letters", m_Problems[0]);
        }
    }
}

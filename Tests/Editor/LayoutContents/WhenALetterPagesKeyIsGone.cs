using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A page whose letters no sheet holds.</summary>
    internal sealed class WhenALetterPagesKeyIsGone
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckNameEntry(new LetterPage { Command = nameof(INameEntryMenu.ShowPage), Letters = "PartyMenu/Gone" }, NameEntryLayout.Confirm());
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
            StringAssert.Contains("has the letters key PartyMenu/Gone, which no sheet holds", m_Problems[0]);
        }
    }
}

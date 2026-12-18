using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A Codex layout with its counts and pages but no list.</summary>
    internal sealed class WhenACodexLayoutHasNoList
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new Label { name = "Page" });
            layout.Add(new Label { name = "Pages" });
            layout.Add(new Label { name = "Found" });
            layout.Add(new Label { name = "Total" });

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckElements("Codex", typeof(CodexMenuUI), layout, m_Problems);
        }

        [Test]
        public void ThenTheListIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Codex: there is no ScrollView named Codex, which CodexMenuUI finds by name", m_Problems[0]);
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Codex menu's layout with no entry at all.</summary>
    internal sealed class WhenACodexLayoutHasNoCategory
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckCodexCategories("Codex", typeof(CodexMenuUI), new VisualElement(), m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Codex: it has no CodexMenuEntry, so there is no category to list", m_Problems[0]);
        }
    }
}

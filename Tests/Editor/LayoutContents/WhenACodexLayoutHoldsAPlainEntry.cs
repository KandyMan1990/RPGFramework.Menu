using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Codex menu's layout holding a plain entry beside its Bestiary.</summary>
    internal sealed class WhenACodexLayoutHoldsAPlainEntry
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new CodexMenuEntry { name = "Bestiary", Category = NamesToCheck.BESTIARY });
            layout.Add(new MenuEntry { name = "Back" });

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckCodexCategories("Codex", typeof(CodexMenuUI), layout, m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Codex: the entry 'Back' is no CodexMenuEntry", m_Problems[0]);
        }
    }
}

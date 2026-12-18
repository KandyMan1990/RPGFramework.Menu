using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A menu's layout holding an entry's title of its own, outside the codex slot's layout.</summary>
    internal sealed class WhenACodexSlotElementIsOutsideTheSlot
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new CodexTitle());

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckCodexSlotElements("Party", layout, m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Party: a codex slot element, CodexTitle, is outside the codex slot's layout", m_Problems[0]);
        }
    }
}

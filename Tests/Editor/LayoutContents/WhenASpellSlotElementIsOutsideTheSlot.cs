using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A menu's layout holding a spell's name of its own, outside the magic slot's layout.</summary>
    internal sealed class WhenASpellSlotElementIsOutsideTheSlot
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new SpellName());

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckSpellSlotElements("Magic", layout, m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Magic: a spell slot element, SpellName, is outside the magic slot's layout", m_Problems[0]);
        }
    }
}

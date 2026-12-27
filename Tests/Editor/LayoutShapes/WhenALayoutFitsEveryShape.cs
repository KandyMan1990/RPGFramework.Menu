using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutShapes
{
    /// <summary>A layout of the size the menus have, 1003 units high.</summary>
    internal sealed class WhenALayoutFitsEveryShape
    {
        private LaidOutScreen m_Screen;
        private List<string>  m_Warnings;

        [SetUp]
        public void SetUp()
        {
            m_Screen   = new LaidOutScreen();
            m_Warnings = new List<string>();

            VisualElement layout = new VisualElement { name = "Frame" };
            Label         page   = new Label("1 of 2") { name = "Page" };

            layout.style.flexShrink     = 0f;
            layout.style.width          = 1728f;
            layout.style.height         = 1003f;
            layout.style.justifyContent = Justify.FlexEnd;
            layout.Add(page);

            MenuLayoutShapesCheck.CheckLayout("Test", layout, m_Screen, m_Warnings);
        }

        [TearDown]
        public void TearDown()
        {
            ((IDisposable)m_Screen).Dispose();
        }

        [Test]
        public void ThenNothingIsSaid()
        {
            Assert.That(m_Warnings, Is.Empty);
        }
    }
}

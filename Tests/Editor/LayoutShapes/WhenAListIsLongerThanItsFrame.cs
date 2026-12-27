using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutShapes
{
    /// <summary>A scrolling list whose rows are longer than any screen, as a list is meant to be.</summary>
    internal sealed class WhenAListIsLongerThanItsFrame
    {
        private LaidOutScreen m_Screen;
        private List<string>  m_Warnings;

        [SetUp]
        public void SetUp()
        {
            m_Screen   = new LaidOutScreen();
            m_Warnings = new List<string>();

            ScrollView    layout = new ScrollView();
            VisualElement rows   = new VisualElement();

            layout.style.height   = 600f;
            rows.style.flexShrink = 0f;
            rows.style.height     = 5000f;
            layout.Add(rows);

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

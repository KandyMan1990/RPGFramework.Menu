using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutShapes
{
    /// <summary>A layout 1150 units high, its page number at the foot: a screen of 16 by 9 or wider is 1080 high, one of 16 by 10 1200.</summary>
    internal sealed class WhenALayoutIsTallerThanAWideScreen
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
            layout.style.height         = 1150f;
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
        public void ThenWhatFallsOffIsNamed()
        {
            StringAssert.Contains("'Page'", m_Warnings[0]);
        }

        [Test]
        public void ThenEachShapeItFallsOffIsNamed()
        {
            Assert.That(m_Warnings.Count, Is.EqualTo(2));
            StringAssert.Contains("16:9", m_Warnings[0]);
            StringAssert.Contains("21:9", m_Warnings[1]);
        }
    }
}

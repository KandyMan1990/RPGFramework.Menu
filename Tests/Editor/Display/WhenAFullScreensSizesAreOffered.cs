using NUnit.Framework;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Display
{
    internal sealed class WhenAFullScreensSizesAreOffered
    {
        private FakeDisplay  m_Display;
        private Vector2Int[] m_Windows;

        [SetUp]
        public void SetUp()
        {
            m_Display = new FakeDisplay();
            m_Windows = new[] { new Vector2Int(3840, 2160), new Vector2Int(1280, 720), new Vector2Int(2560, 1440), new Vector2Int(1920, 1080) };
        }

        [Test]
        public void ThenTheyAreTheDisplaysNoneSmallerThanTheSmallestWindow()
        {
            CollectionAssert.AreEqual(new[] { new Vector2Int(1920, 1080), new Vector2Int(2560, 1440) }, DisplayChoices.SizesOn(m_Display, m_Windows));
        }

        [Test]
        public void ThenADisplaySmallerThanEveryWindowOffersNone()
        {
            m_Display.FullScreenSizes = new[] { new Vector2Int(1024, 768) };

            CollectionAssert.IsEmpty(DisplayChoices.SizesOn(m_Display, m_Windows));
        }
    }
}

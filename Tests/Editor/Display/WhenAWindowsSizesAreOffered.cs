using NUnit.Framework;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Display
{
    /// <summary>Four windows named out of order, two of them too large for the display.</summary>
    internal sealed class WhenAWindowsSizesAreOffered
    {
        private FakeDisplay  m_Display;
        private Vector2Int[] m_Windows;

        [SetUp]
        public void SetUp()
        {
            m_Display = new FakeDisplay();
            m_Windows = new[] { new Vector2Int(3840, 2160), new Vector2Int(1280, 720), new Vector2Int(2560, 1440), new Vector2Int(1920, 1080) };

            m_Display.IsFullScreen = false;
        }

        [Test]
        public void ThenThoseThatFitAreSmallestFirst()
        {
            CollectionAssert.AreEqual(new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080) }, DisplayChoices.SizesOn(m_Display, m_Windows));
        }

        [Test]
        public void ThenTheLargestThatFitsIsTheOneOpened()
        {
            Assert.AreEqual(new Vector2Int(1920, 1080), DisplayChoices.LargestWindow(m_Display, m_Windows));
        }

        [Test]
        public void ThenOnATinyDisplayTheSmallestIsOfferedStill()
        {
            m_Display.Room = new Vector2Int(1024, 700);

            CollectionAssert.AreEqual(new[] { new Vector2Int(1280, 720) }, DisplayChoices.SizesOn(m_Display, m_Windows));
            Assert.AreEqual(new Vector2Int(1280, 720), DisplayChoices.LargestWindow(m_Display, m_Windows));
        }

        [Test]
        public void ThenTheLayoutsOwnListIsNotReordered()
        {
            DisplayChoices.SizesOn(m_Display, m_Windows);

            Assert.AreEqual(new Vector2Int(3840, 2160), m_Windows[0]);
        }
    }
}

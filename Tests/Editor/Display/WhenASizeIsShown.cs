using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Display
{
    internal sealed class WhenASizeIsShown
    {
        private string m_Text;

        [SetUp]
        public void SetUp()
        {
            m_Text = MenuFormat.Size(new Vector2Int(1920, 1080));
        }

        [Test]
        public void ThenItsSidesAreNotGrouped()
        {
            Assert.AreEqual("1920 × 1080", m_Text);
        }
    }
}

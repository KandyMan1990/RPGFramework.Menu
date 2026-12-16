using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>Another element taking the cursor from the field, as the pointer may where a layout leaves one uncovered.</summary>
    internal sealed class WhenTheCursorLeavesTheField
    {
        private NameFieldPanel m_Panel;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Panel = new NameFieldPanel();

            yield return m_Panel.Type("Bob");

            m_Panel.Other.Focus();
        }

        [TearDown]
        public void TearDown()
        {
            m_Panel.Close();
        }

        [Test]
        public void ThenTheNameIsWhatWasTyped()
        {
            Assert.AreEqual("Bob", m_Panel.Name.Text);
        }

        [Test]
        public void ThenWhatTookTheCursorKeepsIt()
        {
            Assert.AreSame(m_Panel.Other, m_Panel.Focused);
        }
    }
}

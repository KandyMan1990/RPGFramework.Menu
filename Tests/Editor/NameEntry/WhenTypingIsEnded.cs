using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>Enter pressed on a name typed in the field.</summary>
    internal sealed class WhenTypingIsEnded
    {
        private NameFieldPanel m_Panel;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Panel = new NameFieldPanel();

            yield return m_Panel.Type("Bob");

            m_Panel.Press(KeyCode.Return);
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
        public void ThenTheFieldIsClosed()
        {
            Assert.IsFalse(m_Panel.IsOpen);
        }

        [Test]
        public void ThenTheCursorIsBackOnTheEntry()
        {
            Assert.AreSame(m_Panel.Entry, m_Panel.Focused);
        }
    }
}

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>Enter pressed as an IME composes a name in the field, which reaches the field in the same frame.</summary>
    internal sealed class WhenEnterEndsAComposition
    {
        private InputTestFixture m_InputSystem;
        private NameFieldPanel   m_Panel;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_InputSystem = new InputTestFixture();
            m_InputSystem.Setup();

            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();

            m_Panel = new NameFieldPanel();

            yield return m_Panel.Type("Bob");

            keyboard.OnIMECompositionChanged(new IMECompositionString("ni"));
            keyboard.OnIMECompositionChanged(new IMECompositionString(string.Empty));

            m_Panel.Press(KeyCode.Return);
        }

        [TearDown]
        public void TearDown()
        {
            m_Panel.Close();
            m_InputSystem.TearDown();
        }

        [Test]
        public void ThenTheFieldIsStillOpen()
        {
            Assert.IsTrue(m_Panel.IsOpen);
        }

        [Test]
        public void ThenTheNameIsAsItWas()
        {
            Assert.AreEqual("Ann", m_Panel.Name.Text);
        }
    }
}

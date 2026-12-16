using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>Text from a keyboard or an IME in place of the name, which is at most six letters and eighteen bytes.</summary>
    internal sealed class WhenANameIsTypedInTheField
    {
        private TypedName m_Name;

        [SetUp]
        public void SetUp()
        {
            m_Name = TypedNames.From("Ann");
        }

        [Test]
        public void ThenItIsTheName()
        {
            m_Name.Replace("Bob");

            Assert.AreEqual("Bob", m_Name.Text);
        }

        [Test]
        public void ThenItIsCutToTheLongest()
        {
            m_Name.Replace("Gabriella");

            Assert.AreEqual("Gabrie", m_Name.Text);
        }

        [Test]
        public void ThenNoLetterIsCutInHalf()
        {
            // Each letter is five bytes with the accents on it, so three fit the eighteen and only part of the fourth would.
            m_Name.Replace("e\u0301\u0301e\u0301\u0301e\u0301\u0301e\u0301\u0301");

            Assert.AreEqual("e\u0301\u0301e\u0301\u0301e\u0301\u0301", m_Name.Text);
        }

        [Test]
        public void ThenControlCharactersAreLeftOut()
        {
            m_Name.Replace("B\to\nb\u2028\u0007");

            Assert.AreEqual("Bob", m_Name.Text);
        }
    }
}

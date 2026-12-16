using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A letter typed after the default.</summary>
    internal sealed class WhenALetterIsTyped
    {
        private TypedName m_Name;
        private bool      m_Added;

        [SetUp]
        public void SetUp()
        {
            m_Name  = TypedNames.From("Ann");
            m_Added = m_Name.Add("a");
        }

        [Test]
        public void ThenItIsAdded()
        {
            Assert.IsTrue(m_Added);
            Assert.AreEqual("Anna", TypedNames.TextOf(m_Name));
        }
    }
}

using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A letter typed after the longest name.</summary>
    internal sealed class WhenANameIsFull
    {
        private TypedName m_Name;
        private bool      m_Added;

        [SetUp]
        public void SetUp()
        {
            m_Name  = TypedNames.From("Robert");
            m_Added = m_Name.Add("a");
        }

        [Test]
        public void ThenTheLetterIsRefused()
        {
            Assert.IsFalse(m_Added);
        }

        [Test]
        public void ThenTheNameIsUnchanged()
        {
            Assert.AreEqual("Robert", TypedNames.TextOf(m_Name));
        }
    }
}

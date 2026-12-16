using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A name with letters to spare, but two bytes left of those it is kept in, and a letter of three typed.</summary>
    internal sealed class WhenALetterWouldPassTheBytes
    {
        private TypedName m_Name;

        [SetUp]
        public void SetUp()
        {
            m_Name = new TypedName("Ann", 6, 5);
        }

        [Test]
        public void ThenItIsRefused()
        {
            Assert.IsFalse(m_Name.Add("\u3042"));
            Assert.AreEqual("Ann", TypedNames.TextOf(m_Name));
        }

        [Test]
        public void ThenASmallerOneIsAdded()
        {
            Assert.IsTrue(m_Name.Add("\u00E9"));
        }
    }
}

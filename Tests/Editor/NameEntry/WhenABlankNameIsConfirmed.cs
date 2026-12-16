using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A name of spaces alone, and then none, confirmed.</summary>
    internal sealed class WhenABlankNameIsConfirmed
    {
        private FakeChosenNames m_Names;
        private TypedName       m_Name;

        [SetUp]
        public void SetUp()
        {
            m_Names = new FakeChosenNames();
            m_Name  = TypedNames.From(string.Empty);
        }

        [Test]
        public void ThenSpacesAreRefused()
        {
            m_Name.Add(" ");

            Assert.IsFalse(m_Name.Confirm(m_Names, TypedNames.CHARACTER));
            Assert.IsNull(m_Names.Kept);
        }

        [Test]
        public void ThenAnEmptyOneIsRefusedThoughItIsTheDefault()
        {
            Assert.IsFalse(m_Name.Confirm(m_Names, TypedNames.CHARACTER));
            Assert.IsFalse(m_Names.Cleared);
        }
    }
}

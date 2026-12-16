using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A name of the player's own confirmed.</summary>
    internal sealed class WhenANameIsConfirmed
    {
        private FakeChosenNames m_Names;
        private bool            m_Confirmed;

        [SetUp]
        public void SetUp()
        {
            TypedName name = TypedNames.From("Ann");

            m_Names = new FakeChosenNames();

            name.Add("a");
            m_Confirmed = name.Confirm(m_Names, TypedNames.CHARACTER);
        }

        [Test]
        public void ThenItIsKeptForTheCharacter()
        {
            Assert.IsTrue(m_Confirmed);
            Assert.AreEqual(TypedNames.CHARACTER, m_Names.Character);
            Assert.AreEqual("Anna", m_Names.Kept);
        }
    }
}

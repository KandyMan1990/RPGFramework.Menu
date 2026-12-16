using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>The default put back after a change.</summary>
    internal sealed class WhenTheDefaultIsPutBack
    {
        private TypedName m_Name;

        [SetUp]
        public void SetUp()
        {
            m_Name = TypedNames.From("Ann");

            m_Name.DeleteLast();
            m_Name.Add("a");
            m_Name.PutDefaultBack();
        }

        [Test]
        public void ThenTheNameIsTheDefault()
        {
            Assert.AreEqual("Ann", TypedNames.TextOf(m_Name));
        }

        [Test]
        public void ThenConfirmingItKeepsNoName()
        {
            FakeChosenNames names = new FakeChosenNames();

            Assert.IsTrue(m_Name.Confirm(names, TypedNames.CHARACTER));
            Assert.IsTrue(names.Cleared);
            Assert.IsNull(names.Kept);
        }
    }
}

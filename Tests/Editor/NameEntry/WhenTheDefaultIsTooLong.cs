using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A default longer than the longest name, as a translation can be.</summary>
    internal sealed class WhenTheDefaultIsTooLong
    {
        private TypedName m_Name;

        [SetUp]
        public void SetUp()
        {
            m_Name = TypedNames.From("Roberta");
        }

        [Test]
        public void ThenItIsCutToTheLongest()
        {
            Assert.AreEqual("Robert", TypedNames.TextOf(m_Name));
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

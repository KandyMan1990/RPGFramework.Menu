using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>The last letter taken off.</summary>
    internal sealed class WhenTheLastLetterIsDeleted
    {
        [Test]
        public void ThenTheOthersStay()
        {
            TypedName name = TypedNames.From("Ann");

            name.DeleteLast();

            Assert.AreEqual("An", TypedNames.TextOf(name));
        }

        // An e and an acute accent of its own, two characters and one letter.
        [Test]
        public void ThenAnAccentGoesWithItsLetter()
        {
            TypedName name = TypedNames.From("Ren");

            name.Add("e\u0301");
            Assert.AreEqual(4, name.Letters.Length);

            name.DeleteLast();

            Assert.AreEqual("Ren", TypedNames.TextOf(name));
        }

        [Test]
        public void ThenAnEmptyNameStaysEmpty()
        {
            TypedName name = TypedNames.From(string.Empty);

            name.DeleteLast();

            Assert.AreEqual(0, name.Letters.Length);
        }
    }
}

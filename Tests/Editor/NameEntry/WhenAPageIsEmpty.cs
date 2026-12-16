using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A page whose text the player's language leaves empty, or holds only blank lines.</summary>
    internal sealed class WhenAPageIsEmpty
    {
        [Test]
        public void ThenItHasNoPlaces()
        {
            Assert.AreEqual(0, new LetterGrid(string.Empty).Places);
        }

        [Test]
        public void ThenBlankLinesAreNoPlaces()
        {
            Assert.AreEqual(0, new LetterGrid("  \n\n ").Places);
        }
    }
}

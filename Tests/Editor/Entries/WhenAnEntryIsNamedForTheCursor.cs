using NUnit.Framework;
using RPGFramework.Hashing;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Entries
{
    internal sealed class WhenAnEntryIsNamedForTheCursor
    {
        [Test]
        public void ThenItsNameInTheLayoutIsFirst()
        {
            Assert.AreEqual(Fnv1a64.Hash("KeyItems"), new MenuEntry { name = "KeyItems", Command = "Use" }.ToCursorName());
        }

        [Test]
        public void ThenOneWithoutIsNamedForTheMenuItOpens()
        {
            Assert.AreEqual(Fnv1a64.Hash("Equip"), new MenuEntry { Opens = "Equip" }.ToCursorName());
        }

        [Test]
        public void ThenOneThatOpensNoneIsNamedForItsCommand()
        {
            Assert.AreEqual(Fnv1a64.Hash("Sort"), new MenuEntry { Command = "Sort" }.ToCursorName());
        }

        [Test]
        public void ThenACodexEntryIsNamedForItsCategory()
        {
            Assert.AreEqual(Fnv1a64.Hash("Bestiary"), new CodexMenuEntry { Category = "Bestiary", Command = "List" }.ToCursorName());
        }

        [Test]
        public void ThenOneThatDoesNothingHasNoName()
        {
            Assert.AreEqual(0UL, new MenuEntry().ToCursorName());
        }
    }
}

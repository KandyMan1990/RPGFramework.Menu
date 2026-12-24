using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Declarations
{
    /// <summary>The project's declared menus listed for another module's editor, as Field's offers them to a script.</summary>
    internal sealed class WhenTheDeclaredMenusAreListed
    {
        private IMenuNames m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new DeclaredMenuNames();
        }

        [Test]
        public void ThenEveryFrameworkMenuIsListed()
        {
            for (int i = 0; i < MenusToCheck.Framework.Length; i++)
            {
                CollectionAssert.Contains(m_Names.Names, MenusToCheck.Framework[i].Name);
            }
        }

        [Test]
        public void ThenTheShopMenuIsOpenedOnAShop()
        {
            m_Names.TryGetArgument(MenuIds.SHOP, out MenuArgumentType argument);

            Assert.AreEqual(MenuArgumentType.Shop, argument);
        }

        [Test]
        public void ThenNameEntryIsOpenedOnACharacter()
        {
            m_Names.TryGetArgument(MenuIds.NAME_ENTRY, out MenuArgumentType argument);

            Assert.AreEqual(MenuArgumentType.Character, argument);
        }

        [Test]
        public void ThenTheCodexIsOpenedOnACodexEntry()
        {
            m_Names.TryGetArgument(MenuIds.CODEX, out MenuArgumentType argument);

            Assert.AreEqual(MenuArgumentType.CodexEntry, argument);
        }

        [Test]
        public void ThenTheSaveMenuIsOpenedOnNothing()
        {
            Assert.IsTrue(m_Names.TryGetArgument(MenuIds.SAVE, out MenuArgumentType argument));
            Assert.AreEqual(MenuArgumentType.None, argument);
        }

        [Test]
        public void ThenANameNoMenuDeclaresIsNotFound()
        {
            Assert.IsFalse(m_Names.TryGetArgument("Savee", out MenuArgumentType _));
        }
    }
}

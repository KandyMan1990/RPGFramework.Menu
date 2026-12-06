using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Hashing;

namespace RPGFramework.Menu.Tests.Database
{
    /// <summary>A game's Bestiary menu declared, and added under another menu's id.</summary>
    internal sealed class WhenAGameMenuIsAddedUnderAnotherId
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();

            MenuDatabase         database = new MenuDatabase();
            IMenuDatabaseBuilder builder  = database;
            builder.Add<IBestiaryMenu>(Fnv1a64.Hash("Journal"));

            m_Problems = MenusToCheck.CheckDatabase(database, m_Menus.Provider, new DeclaredMenu(MenusToCheck.BESTIARY, typeof(IBestiaryMenu)));
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("IBestiaryMenu is declared as 'Bestiary' but added to the menu database under another id", m_Problems[0]);
        }
    }
}

using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// A provider whose party menu has an entry greyed by Gold and one by GoldMaximum, and whose save slot shows Gold
    /// and a field of the record Hero, asked what reads Gold and what reads Hero.
    /// </summary>
    internal sealed class WhenAVariablesReadersAreFound
    {
        private const string LAYOUTS = "Packages/com.rpgframework.menu/Tests/Editor/Layouts/";

        private MenusToCheck m_Menus;
        private string[]     m_GoldReaders;
        private string[]     m_HeroReaders;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();

            VisualTreeAsset greyed = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUTS + "GreyedByGold.uxml");
            VisualTreeAsset shows  = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUTS + "ShowsGold.uxml");

            m_Menus.SetLayout(MenuIds.PARTY, greyed);
            m_Menus.SetSaveSlot(shows);

            IVariableReaders reader = new MenuVariableReaders(new[] { m_Menus.Provider });

            m_GoldReaders = reader.ReadersOf(null, "Gold", 1);
            m_HeroReaders = reader.ReadersOf(null, "Hero", 2);
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenAnEntrysWhenIsListed()
        {
            CollectionAssert.Contains(m_GoldReaders, "the layout GreyedByGold's entry 'Shop'");
        }

        [Test]
        public void ThenALongerNameIsNot()
        {
            CollectionAssert.DoesNotContain(m_GoldReaders, "the layout GreyedByGold's entry 'Bank'");
        }

        [Test]
        public void ThenASaveSlotsValueIsListed()
        {
            CollectionAssert.Contains(m_GoldReaders, "the save slot ShowsGold's SaveSlotNumber 'Money'");
        }

        [Test]
        public void ThenARecordsFieldCountsAsTheRecord()
        {
            CollectionAssert.AreEqual(new[] { "the save slot ShowsGold's SaveSlotNumber 'Level'" }, m_HeroReaders);
        }
    }
}

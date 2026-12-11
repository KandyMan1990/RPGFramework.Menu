using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// A provider whose party menu has an entry greyed by Gil and one by GilMaximum, and whose save slot shows Gil and
    /// a field of the record Hero, asked what reads Gil and what reads Hero.
    /// </summary>
    internal sealed class WhenAVariablesReadersAreFound
    {
        private const string LAYOUTS = "Packages/com.rpgframework.menu/Tests/Editor/Layouts/";

        private MenusToCheck m_Menus;
        private string[]     m_GilReaders;
        private string[]     m_HeroReaders;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();

            VisualTreeAsset greyed = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUTS + "GreyedByGil.uxml");
            VisualTreeAsset shows  = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUTS + "ShowsGil.uxml");

            m_Menus.SetLayout(MenuIds.PARTY, greyed);
            m_Menus.SetSaveSlot(shows);

            IVariableReaders reader = new MenuVariableReaders(new[] { m_Menus.Provider });

            m_GilReaders  = reader.ReadersOf(null, "Gil", 1);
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
            CollectionAssert.Contains(m_GilReaders, "the layout GreyedByGil's entry 'Shop'");
        }

        [Test]
        public void ThenALongerNameIsNot()
        {
            CollectionAssert.DoesNotContain(m_GilReaders, "the layout GreyedByGil's entry 'Bank'");
        }

        [Test]
        public void ThenASaveSlotsValueIsListed()
        {
            CollectionAssert.Contains(m_GilReaders, "the save slot ShowsGil's SaveSlotNumber 'Money'");
        }

        [Test]
        public void ThenARecordsFieldCountsAsTheRecord()
        {
            CollectionAssert.AreEqual(new[] { "the save slot ShowsGil's SaveSlotNumber 'Level'" }, m_HeroReaders);
        }
    }
}

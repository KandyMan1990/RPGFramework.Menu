using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tests.Tutorials.Fakes;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>
    /// The layout beside this file, <c>EntriesToGoTo.uxml</c>, as the party menu's: an entry opening Item, one opening Config,
    /// one named UseOnOne, two running Discard and a page of letters; and an item, a slash.
    /// </summary>
    internal sealed class WhenTheCursorsNamesAreListed
    {
        private const string LAYOUT = "Packages/com.rpgframework.menu/Tests/Editor/Tutorials/EntriesToGoTo.uxml";

        private CursorNames m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new CursorNames();

            m_Names.AddLayout(MenuIds.PARTY, AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUT), new FakeLetters());
            m_Names.AddAll("Items", new[] { "/" });
        }

        [Test]
        public void ThenAnEntryGoesByTheMenuItOpens()
        {
            Assert.IsTrue(m_Names.Holds("Item"));
        }

        [Test]
        public void ThenAnEntryWithANameGoesByThatAlone()
        {
            Assert.IsTrue(m_Names.Holds("UseOnOne") && !m_Names.Holds("Use"));
        }

        [Test]
        public void ThenTwoEntriesGoingByOneNameShareIt()
        {
            Assert.IsTrue(m_Names.IsShared("Discard"));
        }

        [Test]
        public void ThenAnEntryOpeningAMenuNoTutorialCanIsRefused()
        {
            Assert.IsTrue(m_Names.IsRefused("Config"));
        }

        [Test]
        public void ThenAnyOtherEntryIsNot()
        {
            Assert.IsFalse(m_Names.IsRefused("Item"));
        }

        [Test]
        public void ThenALetterOfOneLanguageIsThere()
        {
            Assert.IsTrue(m_Names.Holds("É"));
        }

        [Test]
        public void ThenAGapBetweenLettersIsNot()
        {
            Assert.IsFalse(m_Names.Holds(" "));
        }

        [Test]
        public void ThenALabelStandsForItsName()
        {
            Assert.AreEqual("/", m_Names.NameOf("Items/Slash"));
        }

        [Test]
        public void ThenAnEntryIsListedUnderItsMenu()
        {
            CollectionAssert.Contains(m_Names.Labels, "Party/UseOnOne");
        }
    }
}

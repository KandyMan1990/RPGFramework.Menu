using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>An entry's help, in the PartyMenu sheet, showing a word from the Items sheet.</summary>
    internal sealed class WhenAHelpTextNamesAWordNotLoaded
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            m_Names.Texts.GiveAWord(NamesToCheck.HELP, "Items/Potion");
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            List<string> problems = m_Names.CheckTexts(Entry());

            Assert.AreEqual(1, problems.Count);
            StringAssert.Contains("the help 'PartyMenu/SaveHelp' names [Items/Potion], but the layout does not load the sheet Items", problems[0]);
        }

        [Test]
        public void ThenALayoutChoosingFromThatSheetLoadsIt()
        {
            Label label = new Label();

            label.SetBinding("text", new DynamicLocalisedText { Sheet = "Items" });

            CollectionAssert.IsEmpty(m_Names.CheckTexts(Entry(), label));
        }

        [Test]
        public void ThenAWordFromItsOwnSheetIsLoaded()
        {
            m_Names.Texts.GiveAWord(NamesToCheck.HELP, "PartyMenu/Save");

            CollectionAssert.IsEmpty(m_Names.CheckTexts(Entry()));
        }

        private static MenuEntry Entry()
        {
            return new MenuEntry { Help = NamesToCheck.HELP };
        }
    }
}

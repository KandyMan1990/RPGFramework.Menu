using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tests.LayoutContents;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>One thing wrong at a time, each refusing the export with a problem that says what.</summary>
    internal sealed class WhenATutorialIsWrong
    {
        private const string OPENED_ON = "m_OpenedOn";
        private const string SAVE      = "m_Save";
        private const string MISSING   = "Missing";

        private TutorialToCheck m_Tutorial;

        [SetUp]
        public void SetUp()
        {
            m_Tutorial = new TutorialToCheck();
        }

        [TearDown]
        public void TearDown()
        {
            m_Tutorial.Destroy();
        }

        [Test]
        public void ThenOneWithNoNameIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.NAME, string.Empty);

            AssertRefused("Tutorial 0 has no name");
        }

        [Test]
        public void ThenTwoOfOneNameAreRefused()
        {
            m_Tutorial.Repeat();

            AssertRefused("Equipping is the name of more than one tutorial");
        }

        [Test]
        public void ThenACodexEntryThereIsNotIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.CODEX_ENTRY, MISSING);

            AssertRefused("Equipping belongs to the codex entry Missing, which the codex does not have");
        }

        [Test]
        public void ThenTwoOfOneCodexEntryAreRefused()
        {
            m_Tutorial.RepeatAs("Buying");

            AssertRefused("Buying belongs to the codex entry HowToEquip, as Equipping does");
        }

        [Test]
        public void ThenOneWithNoMenuIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.MENU, string.Empty);

            AssertRefused("Equipping has no menu to open");
        }

        [Test]
        public void ThenOneWhoseMenuIsNotDeclaredIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.MENU, MISSING);

            AssertRefused("opens the menu Missing, which no menu declares");
        }

        [Test]
        public void ThenOneOpeningAMenuThatWritesFilesIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.MENU, MenuIds.SAVE);

            AssertRefused("opens Save, which writes the game's files or leaves the menus");
        }

        [Test]
        public void ThenAShopTheProjectLacksIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.MENU, MenuIds.SHOP);
            m_Tutorial.Set(OPENED_ON, MISSING);

            AssertRefused("opens Shop on Missing, which the project does not have");
        }

        [Test]
        public void ThenNoShopIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.MENU, MenuIds.SHOP);

            AssertRefused("opens Shop on nothing, where it needs a shop");
        }

        [Test]
        public void ThenTheCodexOpenedOnNothingIsNotRefused()
        {
            m_Tutorial.Set(TutorialEntry.MENU, MenuIds.CODEX);

            CollectionAssert.IsEmpty(m_Tutorial.Problems);
        }

        [Test]
        public void ThenAMissingNumberIsRefused()
        {
            m_Tutorial.Set(TutorialEntry.MENU, TutorialToCheck.COUNTER);

            AssertRefused("opens Counter, which is opened on a number, and gives it none");
        }

        [Test]
        public void ThenOneWithNoSaveIsRefused()
        {
            m_Tutorial.Set(SAVE, string.Empty);

            AssertRefused("Equipping has no save to play on");
        }

        [Test]
        public void ThenAScenarioTheProjectLacksIsRefused()
        {
            m_Tutorial.Set(SAVE, MISSING);

            AssertRefused("plays on the scenario Missing, which the project does not have");
        }

        [Test]
        public void ThenASheetTheProjectLacksIsRefused()
        {
            m_Tutorial.SetSheets(TutorialToCheck.SHEET, MISSING);

            AssertRefused("lists the sheet 'Missing', which the project does not have");
        }

        [Test]
        public void ThenOneWithNoStepsIsRefused()
        {
            m_Tutorial.SetSteps();

            AssertRefused("Equipping has no steps");
        }

        [Test]
        public void ThenWordsWithNoKeyAreRefused()
        {
            m_Tutorial.SetStep(TutorialToCheck.WORDS, TutorialStepEntry.TEXT, string.Empty);

            AssertRefused("Equipping's step 1 has no words to show");
        }

        [Test]
        public void ThenWordsNoSheetHasAreRefused()
        {
            m_Tutorial.Texts.TakeAway(TutorialToCheck.TEXT);

            AssertRefused("Equipping's step 1 shows [Lessons/Welcome], which no sheet has");
        }

        [Test]
        public void ThenWordsWithAWrongCommandAreRefused()
        {
            m_Tutorial.Texts.GiveAProblem(TutorialToCheck.TEXT);

            AssertRefused($"shows [Lessons/Welcome], whose text in {FakeMenuTexts.PROBLEM}");
        }

        [Test]
        public void ThenWordsWhoseSheetItDoesNotListAreRefused()
        {
            m_Tutorial.SetSheets();

            AssertRefused("shows [Lessons/Welcome]: add the sheet Lessons to the tutorial's");
        }

        [Test]
        public void ThenWordsPuttingInAWordWhoseSheetItDoesNotListAreRefused()
        {
            m_Tutorial.Texts.GiveAWord(TutorialToCheck.TEXT, "Items/Potion");

            AssertRefused("whose text names [Items/Potion]: add the sheet Items to the tutorial's");
        }

        [Test]
        public void ThenGoingToNothingIsRefused()
        {
            m_Tutorial.SetStep(TutorialToCheck.GOING, TutorialStepEntry.GO_TO, string.Empty);

            AssertRefused("Equipping's step 2 goes to nothing");
        }

        [Test]
        public void ThenGoingToANameNothingHasIsRefused()
        {
            m_Tutorial.SetStep(TutorialToCheck.GOING, TutorialStepEntry.GO_TO, MISSING);

            AssertRefused("Equipping's step 2 goes to Missing, which is no menu's entry");
        }

        [Test]
        public void ThenGoingToAnEntryOpeningAMenuThatWritesFilesIsRefused()
        {
            m_Tutorial.SetStep(TutorialToCheck.GOING, TutorialStepEntry.GO_TO, MenuIds.CONFIG);

            AssertRefused("Equipping's step 2 goes to Config, an entry opening a menu that writes the game's files");
        }

        [Test]
        public void ThenGoingToANameTwoEntriesShareIsRefused()
        {
            m_Tutorial.SetStep(TutorialToCheck.GOING, TutorialStepEntry.GO_TO, "Discard");

            AssertRefused("Equipping's step 2 goes to Discard, which two entries of one layout go by");
        }

        [Test]
        public void ThenPressingNoButtonIsRefused()
        {
            m_Tutorial.SetStep(TutorialToCheck.PRESS, TutorialStepEntry.BUTTON, string.Empty);

            AssertRefused("Equipping's step 3 presses no button");
        }

        [Test]
        public void ThenPressingAButtonNoMenuReadsIsRefused()
        {
            m_Tutorial.SetStep(TutorialToCheck.PRESS, TutorialStepEntry.BUTTON, MISSING);

            AssertRefused("Equipping's step 3 presses Missing, which no menu reads");
        }

        [Test]
        public void ThenPressingItNoTimesIsRefused()
        {
            m_Tutorial.SetTimes(0);

            AssertRefused("Equipping's step 3 presses its button 0 times");
        }

        [Test]
        public void ThenWaitingForNoTimeIsRefused()
        {
            m_Tutorial.SetSeconds(0f);

            AssertRefused("Equipping's step 4 waits for no time");
        }

        [Test]
        public void ThenAStepsOtherFieldsAreNotChecked()
        {
            m_Tutorial.SetStep(TutorialToCheck.WAIT, TutorialStepEntry.GO_TO, MISSING);

            CollectionAssert.IsEmpty(m_Tutorial.Problems);
        }

        // The one thing wrong, and nothing else with it.
        private void AssertRefused(string problem)
        {
            string[] problems = m_Tutorial.Problems;

            Assert.AreEqual(1, problems.Length, string.Join("\n", problems));
            StringAssert.Contains(problem, problems[0]);
        }
    }
}

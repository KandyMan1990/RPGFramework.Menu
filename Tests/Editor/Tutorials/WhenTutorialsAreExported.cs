using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Input;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>One tutorial of a step of each kind, on the Item menu, written to its file and read as a player reads it.</summary>
    internal sealed class WhenTutorialsAreExported
    {
        private TutorialToCheck    m_Written;
        private ITutorialDatabase  m_Read;
        private TutorialDefinition m_Tutorial;

        [SetUp]
        public void SetUp()
        {
            m_Written = new TutorialToCheck();
            m_Read    = TutorialFile.Read(m_Written.Write());

            m_Read.TryGetDefinition(Fnv1a64.Hash(TutorialToCheck.NAME), out m_Tutorial);
        }

        [TearDown]
        public void TearDown()
        {
            m_Written.Destroy();
        }

        [Test]
        public void ThenItsProblemsAreNone()
        {
            CollectionAssert.IsEmpty(m_Written.Problems);
        }

        [Test]
        public void ThenItIsThereByItsName()
        {
            Assert.IsNotNull(m_Tutorial);
        }

        [Test]
        public void ThenATutorialItLacksIsNot()
        {
            Assert.IsFalse(m_Read.TryGetDefinition(Fnv1a64.Hash("Another"), out _));
        }

        [Test]
        public void ThenItsPaceIsTheProjects()
        {
            Assert.AreEqual(TutorialToCheck.PACE, m_Read.SecondsBetweenPresses);
        }

        [Test]
        public void ThenItOpensItsMenu()
        {
            Assert.AreEqual(MenuIds.Item, m_Tutorial.Menu);
        }

        [Test]
        public void ThenAMenuOpenedOnNothingIsGivenNothing()
        {
            Assert.AreEqual(0, m_Tutorial.Argument);
        }

        [Test]
        public void ThenItIsFoundForItsCodexEntry()
        {
            Assert.AreEqual(Fnv1a64.Hash(TutorialToCheck.NAME), m_Read.FindFor(Fnv1a64.Hash(TutorialToCheck.ENTRY)));
        }

        [Test]
        public void ThenACodexEntryWithNoTutorialHasNone()
        {
            Assert.AreEqual(0, m_Read.FindFor(Fnv1a64.Hash("Another")));
        }

        [Test]
        public void ThenItsSaveIsTheScenarios()
        {
            CollectionAssert.AreEqual(m_Written.Save, m_Tutorial.Save);
        }

        [Test]
        public void ThenItsSheetsAreThoseItLists()
        {
            CollectionAssert.AreEqual(new[] { Fnv1a64.Hash(TutorialToCheck.SHEET) }, m_Tutorial.Sheets);
        }

        [Test]
        public void ThenItsStepsAreInOrder()
        {
            TutorialStepKind[] kinds = new TutorialStepKind[m_Tutorial.Steps.Length];

            for (int i = 0; i < kinds.Length; i++)
            {
                kinds[i] = m_Tutorial.Steps[i].Kind;
            }

            CollectionAssert.AreEqual(new[] { TutorialStepKind.Words, TutorialStepKind.GoTo, TutorialStepKind.Press, TutorialStepKind.Wait }, kinds);
        }

        [Test]
        public void ThenItsWordsAreTheirKeys()
        {
            Assert.AreEqual(Fnv1a64.Hash(TutorialToCheck.TEXT), m_Tutorial.Steps[TutorialToCheck.WORDS].Name);
        }

        [Test]
        public void ThenItsWordsAreWhereTheyWerePut()
        {
            Assert.AreEqual(TutorialToCheck.Position, m_Tutorial.Steps[TutorialToCheck.WORDS].Position);
        }

        [Test]
        public void ThenItsWordsAreInTheirStyle()
        {
            Assert.AreEqual(DialogueWindowStyle.Thought, m_Tutorial.Steps[TutorialToCheck.WORDS].Style);
        }

        [Test]
        public void ThenItGoesToWhatItNames()
        {
            Assert.AreEqual(Fnv1a64.Hash(TutorialToCheck.GO_TO), m_Tutorial.Steps[TutorialToCheck.GOING].Name);
        }

        [Test]
        public void ThenItPressesItsButton()
        {
            Assert.AreEqual(CoreActions.Cancel, m_Tutorial.Steps[TutorialToCheck.PRESS].Name);
        }

        [Test]
        public void ThenItPressesItAsOftenAsItSays()
        {
            Assert.AreEqual(TutorialToCheck.TIMES, m_Tutorial.Steps[TutorialToCheck.PRESS].Times);
        }

        [Test]
        public void ThenItWaitsAsLongAsItSays()
        {
            Assert.AreEqual(TutorialToCheck.SECONDS, m_Tutorial.Steps[TutorialToCheck.WAIT].Seconds);
        }

        [Test]
        public void ThenWritingItAgainMakesTheSameFile()
        {
            CollectionAssert.AreEqual(m_Written.Write(), m_Written.Write());
        }
    }
}

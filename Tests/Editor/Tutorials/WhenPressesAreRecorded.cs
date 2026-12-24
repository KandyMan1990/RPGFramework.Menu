using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Hashing;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.Tests.Tutorials.Fakes;
using RPGFramework.Menu.Tutorials;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials
{
    internal sealed class WhenPressesAreRecorded
    {
        private static readonly string[] m_Names   = { "Weapon", "Armour", "Shield", "Sword", "Axe", "Hammer", "Spear" };
        private static readonly string[] m_Buttons = { CoreActions.CONFIRM, CoreActions.CANCEL, "Up", "Down", "Left", "Right" };

        private FakeCursorMenu   m_Menu;
        private TutorialRecorder m_Recorder;

        [SetUp]
        public void OpenAMenu()
        {
            m_Menu     = new FakeCursorMenu("Weapon", "Armour", "Shield");
            m_Recorder = new TutorialRecorder(m_Names, m_Buttons);
        }

        [Test]
        public void ThenAMoveGoesToWhatTheCursorIsOnByName()
        {
            MoveTo(1);

            Assert.AreEqual("GoTo Armour", Recorded());
        }

        [Test]
        public void ThenSeveralMovesGoToTheLastAlone()
        {
            MoveTo(1);
            MoveTo(2);

            Assert.AreEqual("GoTo Shield", Recorded());
        }

        [Test]
        public void ThenAChoiceIsConfirmOnIt()
        {
            MoveTo(1);
            Press(CoreActions.Confirm);

            Assert.AreEqual("GoTo Armour, Press Confirm x1", Recorded());
        }

        [Test]
        public void ThenAChoiceOfWhatTheCursorStartedOnGoesToItFirst()
        {
            Press(CoreActions.Confirm);

            Assert.AreEqual("GoTo Weapon, Press Confirm x1", Recorded());
        }

        [Test]
        public void ThenANumberSteppedIsOneButtonSeveralTimes()
        {
            Step(NavigationMoveEvent.Direction.Right);
            Step(NavigationMoveEvent.Direction.Right);
            Step(NavigationMoveEvent.Direction.Right);

            Assert.AreEqual("Press Right x3", Recorded());
        }

        [Test]
        public void ThenAPageTurnedIsAPress()
        {
            m_Recorder.OnMoving(m_Menu);
            m_Menu.ShowPage("Sword", "Axe", "Hammer");
            m_Recorder.OnMoved(NavigationMoveEvent.Direction.Right, m_Menu);

            Assert.AreEqual("Press Right x1", Recorded());
        }

        [Test]
        public void ThenAChoiceOnAPageTurnedToGoesToWhatIsThere()
        {
            ThenAPageTurnedIsAPress();
            Press(CoreActions.Confirm);

            Assert.AreEqual("Press Right x1, GoTo Sword, Press Confirm x1", Recorded());
        }

        [Test]
        public void ThenCancelIsAPressAndNothingElse()
        {
            Press(CoreActions.Cancel);
            Press(CoreActions.Cancel);

            Assert.AreEqual("Press Cancel x2", Recorded());
        }

        [Test]
        public void ThenAButtonNoTutorialCanPressIsLeftOut()
        {
            Press(Fnv1a64.Hash("Debug"));

            Assert.AreEqual(string.Empty, Recorded());
        }

        [Test]
        public void ThenAMenuThatNamesNothingHasItsDirectionsPressed()
        {
            m_Recorder.OnMoving(null);
            m_Recorder.OnMoved(NavigationMoveEvent.Direction.Down, null);

            Assert.AreEqual("Press Down x1", Recorded());
        }

        private void MoveTo(int row)
        {
            m_Recorder.OnMoving(m_Menu);
            m_Menu.PutCursorOn(row);
            m_Recorder.OnMoved(NavigationMoveEvent.Direction.Down, m_Menu);
        }

        private void Step(NavigationMoveEvent.Direction direction)
        {
            m_Recorder.OnMoving(m_Menu);
            m_Recorder.OnMoved(direction, m_Menu);
        }

        private void Press(ulong button)
        {
            m_Recorder.OnPressed(button, m_Menu);
        }

        private string Recorded()
        {
            IReadOnlyList<RecordedStep> steps = m_Recorder.Steps;
            string[]                    texts = new string[steps.Count];

            for (int i = 0; i < steps.Count; i++)
            {
                RecordedStep step = steps[i];

                texts[i] = step.Kind == TutorialStepKind.GoTo ? $"GoTo {step.Name}" : $"Press {step.Name} x{step.Times}";
            }

            return string.Join(", ", texts);
        }
    }
}

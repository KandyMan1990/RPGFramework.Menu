using NUnit.Framework;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The second slot picked, then chosen again.</summary>
    internal sealed class WhenThePickedPlaceIsChosenAgain
    {
        private PartySelection m_Selection;
        private bool           m_ChosenAgain;

        [SetUp]
        public void SetUp()
        {
            m_Selection = Selections.Make(Selections.Party(new[] { 0, 1, 2 }, Selections.AllJoined()));
            m_Selection.Choose(1);
            m_ChosenAgain = m_Selection.Choose(1);
        }

        [Test]
        public void ThenItIsAccepted()
        {
            Assert.IsTrue(m_ChosenAgain);
        }

        [Test]
        public void ThenItIsPutBack()
        {
            Assert.AreEqual(-1, m_Selection.Picked);
        }

        [Test]
        public void ThenNobodyMoves()
        {
            Assert.AreEqual(1, m_Selection.RecordAt(1));
        }
    }
}

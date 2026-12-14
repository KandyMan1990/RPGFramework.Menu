using NUnit.Framework;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The leader picked and put back, then put back again with nothing picked.</summary>
    internal sealed class WhenAPickIsPutBack
    {
        private PartySelection m_Selection;
        private bool           m_PutBack;
        private bool           m_PutBackAgain;

        [SetUp]
        public void SetUp()
        {
            m_Selection = Selections.Make(Selections.Party(new[] { 0, 1, 2 }, Selections.AllJoined()));

            m_Selection.Choose(0);

            m_PutBack      = m_Selection.PutBack();
            m_PutBackAgain = m_Selection.PutBack();
        }

        [Test]
        public void ThenNothingIsPicked()
        {
            Assert.IsTrue(m_PutBack);
            Assert.AreEqual(-1, m_Selection.Picked);
        }

        [Test]
        public void ThenThereIsNothingMoreToPutBack()
        {
            Assert.IsFalse(m_PutBackAgain);
        }

    }
}

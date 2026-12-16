using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>A member's name element, given the name the player chose for them.</summary>
    internal sealed class WhenACharacterHasAChosenName
    {
        private const string CHOSEN = "<b>Bo";

        private PartyMemberName m_Name;

        [SetUp]
        public void SetUp()
        {
            m_Name = new PartyMemberName { Sheet = "Characters" };
            m_Name.ShowChosen(CHOSEN);
        }

        [Test]
        public void ThenItShowsTheName()
        {
            Assert.AreEqual(CHOSEN, m_Name.text);
            Assert.IsNull(m_Name.GetBinding("text"));
        }

        [Test]
        public void ThenATagInItIsShownAsTyped()
        {
            Assert.IsFalse(m_Name.enableRichText);
        }

        [Test]
        public void ThenAMemberWithNoneShowsTheirKeyAgain()
        {
            m_Name.ShowChosen(null);

            Assert.IsNotNull(m_Name.GetBinding("text"));
            Assert.IsTrue(m_Name.enableRichText);
            Assert.AreEqual("Characters", m_Name.Sheet);
        }
    }
}

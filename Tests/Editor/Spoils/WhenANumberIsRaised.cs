using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>What a level raised, as a page writes it beside the number.</summary>
    internal sealed class WhenANumberIsRaised
    {
        [Test]
        public void ThenARiseIsWrittenWithItsSign()
        {
            Assert.AreEqual("+2", SpoilsRaised.Write(2, new FakeLocalisation()));
        }

        [Test]
        public void ThenNoRiseIsNotWritten()
        {
            Assert.IsEmpty(SpoilsRaised.Write(0, new FakeLocalisation()));
        }

        [Test]
        public void ThenAFallIsNotWritten()
        {
            Assert.IsEmpty(SpoilsRaised.Write(-1, new FakeLocalisation()));
        }
    }
}

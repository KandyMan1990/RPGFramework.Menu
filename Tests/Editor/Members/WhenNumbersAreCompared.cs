using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>A number a change would make, against the number now, as the Equip menu shows it.</summary>
    internal sealed class WhenNumbersAreCompared
    {
        [Test]
        public void ThenAHigherOneIsRaised()
        {
            Assert.AreEqual(PartyMemberNumberChange.RAISED_CLASS, PartyMemberNumberChange.ClassOf(4, 9));
        }

        [Test]
        public void ThenALowerOneIsLowered()
        {
            Assert.AreEqual(PartyMemberNumberChange.LOWERED_CLASS, PartyMemberNumberChange.ClassOf(9, 4));
        }

        [Test]
        public void ThenAnEqualOneIsNeither()
        {
            Assert.AreEqual(string.Empty, PartyMemberNumberChange.ClassOf(4, 4));
        }
    }
}

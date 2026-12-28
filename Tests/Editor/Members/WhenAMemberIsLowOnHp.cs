using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>A member about a quarter of their HP, 95 of 380.</summary>
    internal sealed class WhenAMemberIsLowOnHp
    {
        private PartyMember m_Member;

        [SetUp]
        public void SetUp()
        {
            m_Member = new PartyMember();
        }

        [Test]
        public void ThenBelowItTheyAreColoured()
        {
            MemberCondition.Show(m_Member, 94, 380, false);

            Assert.IsTrue(m_Member.ClassListContains(MemberCondition.LOW_HP_CLASS));
        }

        [Test]
        public void ThenAtItTheyAreNot()
        {
            MemberCondition.Show(m_Member, 95, 380, false);

            Assert.IsFalse(m_Member.ClassListContains(MemberCondition.LOW_HP_CLASS));
        }

        [Test]
        public void ThenAStatusIsShownBesideIt()
        {
            MemberCondition.Show(m_Member, 1, 380, true);

            Assert.IsTrue(m_Member.ClassListContains(MemberCondition.LOW_HP_CLASS));
            Assert.IsTrue(m_Member.ClassListContains(MemberCondition.HAS_STATUS_CLASS));
        }
    }
}

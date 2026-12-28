using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>A member at 0 HP, then revived.</summary>
    internal sealed class WhenAMemberIsKnockedOut
    {
        private PartyMember m_Member;

        [SetUp]
        public void SetUp()
        {
            m_Member = new PartyMember();

            MemberCondition.Show(m_Member, 0, 380, false);
        }

        [Test]
        public void ThenTheyAreColouredForIt()
        {
            Assert.IsTrue(m_Member.ClassListContains(MemberCondition.KNOCKED_OUT_CLASS));
        }

        [Test]
        public void ThenTheyAreNotLowOnHpToo()
        {
            Assert.IsFalse(m_Member.ClassListContains(MemberCondition.LOW_HP_CLASS));
        }

        [Test]
        public void ThenRevivedTheyAreColouredNoMore()
        {
            MemberCondition.Show(m_Member, 380, 380, false);

            Assert.IsFalse(m_Member.ClassListContains(MemberCondition.KNOCKED_OUT_CLASS));
        }
    }
}

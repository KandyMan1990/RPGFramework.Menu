using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The member a menu shows inside the leader's slot, and the leader's slot inside the member a menu shows.</summary>
    internal sealed class WhenAMemberHoldsAnother
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            PartyMember  outerSlot   = new PartyMember { PartySlot = 0 };
            ChosenMember outerChosen = new ChosenMember();

            outerSlot.Add(new ChosenMember());
            outerChosen.Add(new PartyMember { PartySlot = 0 });

            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckMembers(outerSlot, outerChosen);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheChosenMemberInsideASlotIsReported()
        {
            Assert.AreEqual(2, m_Problems.Count);
            StringAssert.Contains("a ChosenMember is inside a PartyMember", m_Problems[0]);
        }

        [Test]
        public void ThenTheSlotInsideAChosenMemberIsReported()
        {
            Assert.AreEqual(2, m_Problems.Count);
            StringAssert.Contains("a PartyMember is inside a ChosenMember", m_Problems[1]);
        }
    }
}

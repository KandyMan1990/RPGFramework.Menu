using NUnit.Framework;
using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>A member with no status and most of their HP.</summary>
    internal sealed class WhenAMemberIsWell
    {
        private const string SHEET = "Statuses";

        private PartyMember         m_Member;
        private PartyMemberStatuses m_Statuses;

        [SetUp]
        public void SetUp()
        {
            m_Member   = new PartyMember();
            m_Statuses = new PartyMemberStatuses { Sheet = SHEET };

            m_Member.Add(m_Statuses);
            m_Statuses.HideFrom(0);

            MemberCondition.Show(m_Member, 300, 380, false);
        }

        [Test]
        public void ThenNoStatusIsShown()
        {
            Assert.AreEqual(1, m_Statuses.childCount);
            Assert.AreEqual(DisplayStyle.None, m_Statuses[0].style.display.value);
        }

        [Test]
        public void ThenTheSheetIsNamedForTheMenuToLoad()
        {
            Assert.AreEqual(new[] { Fnv1a64.Hash(SHEET) }, new LocalisedTexts(m_Member).Sheets);
        }

        [Test]
        public void ThenTheyAreNotColoured()
        {
            Assert.IsFalse(m_Member.ClassListContains(MemberCondition.LOW_HP_CLASS));
            Assert.IsFalse(m_Member.ClassListContains(MemberCondition.HAS_STATUS_CLASS));
            Assert.IsFalse(m_Member.ClassListContains(MemberCondition.KNOCKED_OUT_CLASS));
        }
    }
}

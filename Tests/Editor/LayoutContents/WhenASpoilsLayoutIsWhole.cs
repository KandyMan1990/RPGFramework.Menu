using NUnit.Framework;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Two pages, a member's experience and the money on one, the goods and the party's own points on the other, and a notice.</summary>
    internal sealed class WhenASpoilsLayoutIsWhole
    {
        private NamesToCheck    m_Names;
        private VisualElement[] m_Elements;

        [SetUp]
        public void SetUp()
        {
            PartyMember    leader = new PartyMember { Place = 0 };
            SpoilsPage     points = new SpoilsPage();
            SpoilsPage     goods  = new SpoilsPage();
            SpoilsGoodsRow row    = new SpoilsGoodsRow();

            leader.Add(new SpoilsGained { Points = SpoilsPoints.EXPERIENCE });
            leader.Add(new SpoilsToNext { Points = SpoilsPoints.EXPERIENCE });
            leader.Add(new SpoilsRaised { Field = CoreVariables.ROSTER_LEVEL });
            points.Add(leader);
            points.Add(new SpoilsMoney());
            row.Add(new ShopWareName());
            row.Add(new SpoilsGoodsText());
            goods.Add(row);
            goods.Add(new SpoilsGained { Points = NamesToCheck.ABILITY_POINTS });

            m_Names    = new NamesToCheck();
            m_Elements = new VisualElement[] { points, goods, new MenuNotice() };
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenNothingIsReported()
        {
            Assert.IsEmpty(m_Names.CheckSpoils(MenuIds.SPOILS, m_Elements));
        }

        [Test]
        public void ThenEveryOneOfItsElementsIsReportedInAnotherMenus()
        {
            // The notice is any menu's, and the ware's name is the shop slot's check to report.
            Assert.AreEqual(9, m_Names.CheckSpoils(MenuIds.STATUS, m_Elements).Count);
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Elements of the victory screens' that could never show anything, each alone on a page with a notice after it.</summary>
    internal sealed class WhenASpoilsLayoutShowsWhatNobodyGives
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenPointsNoEnemyGivesAreReported()
        {
            StringAssert.Contains("shows the points 'Glory', which no enemy database declares", Check(new SpoilsGained { Points = "Glory" }));
        }

        [Test]
        public void ThenPointsWithoutANameAreReported()
        {
            StringAssert.Contains("a SpoilsToNext names no points", Check(new SpoilsToNext()));
        }

        [Test]
        public void ThenExperienceForThePartyIsReported()
        {
            StringAssert.Contains("it is always a member's, never the party's", Check(new SpoilsGained { Points = SpoilsPoints.EXPERIENCE }));
        }

        [Test]
        public void ThenARiseOfNobodysIsReported()
        {
            StringAssert.Contains("a SpoilsRaised is not inside a PartyMember", Check(new SpoilsRaised { Field = "Level" }));
        }

        [Test]
        public void ThenARiseOfAFieldTheRosterLacksIsReported()
        {
            PartyMember leader = new PartyMember { Place = 0 };

            leader.Add(new SpoilsRaised { Field = "Attack" });

            StringAssert.Contains("a SpoilsRaised shows Attack, which is no field of the map's Roster", Check(leader));
        }

        [Test]
        public void ThenADescriptionOutsideARowIsReported()
        {
            StringAssert.Contains("a SpoilsGoodsText is outside a SpoilsGoodsRow", Check(new SpoilsGoodsText()));
        }

        // The one problem of a page holding only this.
        private string Check(VisualElement element)
        {
            SpoilsPage page = new SpoilsPage();

            page.Add(element);

            List<string> problems = m_Names.CheckSpoils(MenuIds.SPOILS, page, new MenuNotice());

            Assert.AreEqual(1, problems.Count);

            return problems[0];
        }
    }
}

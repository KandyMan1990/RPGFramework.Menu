using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Party select's layout with places for two parties, opened by something for two, and for three.</summary>
    internal sealed class WhenAPartySelectLayoutHasSeveralParties
    {
        private NamesToCheck m_ForTwo;
        private NamesToCheck m_ForThree;

        [SetUp]
        public void SetUp()
        {
            m_ForTwo   = new NamesToCheck(2);
            m_ForThree = new NamesToCheck(3);
        }

        [TearDown]
        public void TearDown()
        {
            m_ForTwo.Destroy();
            m_ForThree.Destroy();
        }

        [Test]
        public void ThenNothingIsReportedWithEverySlotOfEach()
        {
            List<string> problems = m_ForTwo.CheckPartySelect(Places(2));

            Assert.IsEmpty(problems, string.Join("; ", problems));
        }

        [Test]
        public void ThenASlotTheSecondMissesIsReported()
        {
            VisualElement[] places = Places(2);

            ((PartyMember)places[5]).Place = 1;

            List<string> problems = m_ForTwo.CheckPartySelect(places);

            Assert.That(problems, Has.Some.Contains("no PartyMember shows slot 2 of the map's Party in party 1"), string.Join("; ", problems));
            Assert.That(problems, Has.Some.Contains("two PartyMembers show slot 1 in party 1"), string.Join("; ", problems));
        }

        [Test]
        public void ThenOpenedForMoreItIsReported()
        {
            List<string> problems = m_ForThree.CheckPartySelect(Places(2));

            Assert.That(problems, Has.Some.Contains("it has places for 2 parties, and something opens it for 3"), string.Join("; ", problems));
        }

        [Test]
        public void ThenWithPlacesForOneAloneItIsReported()
        {
            List<string> problems = m_ForTwo.CheckPartySelect(Places(1));

            Assert.That(problems, Has.Some.Contains("it has places for one party, and something opens it for 2"), string.Join("; ", problems));
        }

        // Slots 0 to 2 of each party, and the reserve's seven places.
        private static VisualElement[] Places(int parties)
        {
            VisualElement[] places = new VisualElement[parties * 3 + 7];

            for (int i = 0; i < places.Length; i++)
            {
                places[i] = i < parties * 3
                    ? new PartyMember { Party = i / 3, Place = i % 3 }
                    : new PartyMember { Place = i - parties * 3, Reserve = true };
            }

            return places;
        }
    }
}

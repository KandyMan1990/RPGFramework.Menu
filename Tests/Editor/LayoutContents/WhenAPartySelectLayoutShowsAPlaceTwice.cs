using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Party select's layout with the reserve's place 0 twice and no place 7, and the leader's slot twice.</summary>
    internal sealed class WhenAPartySelectLayoutShowsAPlaceTwice
    {
        private NamesToCheck m_Names;
        private List<string> m_ReserveTwice;
        private List<string> m_SlotTwice;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            VisualElement[] reserve = Places(3, 7);
            VisualElement[] slots   = Places(3, 7);

            ((PartyMember)reserve[9]).Place = 0;
            ((PartyMember)slots[2]).Place   = 0;

            m_ReserveTwice = m_Names.CheckPartySelect(reserve);
            m_SlotTwice    = m_Names.CheckPartySelect(slots);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheReservePlaceIsReported()
        {
            Assert.That(m_ReserveTwice, Has.Some.Contains("two PartyMembers show reserve place 0"), string.Join("; ", m_ReserveTwice));
        }

        [Test]
        public void ThenTheSlotIsReported()
        {
            Assert.That(m_SlotTwice, Has.Some.Contains("two PartyMembers show slot 0"), string.Join("; ", m_SlotTwice));
        }

        // Slots 0 to one less than slots, and the reserve's places 0 to one less than reserve.
        private static VisualElement[] Places(int slots, int reserve)
        {
            VisualElement[] places = new VisualElement[slots + reserve];

            for (int i = 0; i < slots; i++)
            {
                places[i] = new PartyMember { Place = i };
            }

            for (int i = 0; i < reserve; i++)
            {
                places[slots + i] = new PartyMember { Place = i, Reserve = true };
            }

            return places;
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Party select's layout with six reserve places, where a roster of eight can leave seven out of the party.</summary>
    internal sealed class WhenAPartySelectLayoutHasTooFewReservePlaces
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            m_Problems = m_Names.CheckPartySelect(Places(3, 6));
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheCountIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count, string.Join("; ", m_Problems));
            StringAssert.Contains("it has 6 reserve places, fewer than the 7 the map's Roster could leave out of the party", m_Problems[0]);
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

using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Party select's layout with the map's three slots and seven reserve places, a roster of eight less its leader.</summary>
    internal sealed class WhenAPartySelectLayoutIsWhole
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            m_Problems = m_Names.CheckPartySelect(Places(3, 7));
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenNothingIsReported()
        {
            Assert.IsEmpty(m_Problems, string.Join("; ", m_Problems));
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

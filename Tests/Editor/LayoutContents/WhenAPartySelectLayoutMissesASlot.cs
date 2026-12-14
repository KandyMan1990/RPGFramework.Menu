using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Party select's layout with two of the map's three slots.</summary>
    internal sealed class WhenAPartySelectLayoutMissesASlot
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            m_Problems = m_Names.CheckPartySelect(Places(2, 7));
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheSlotIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count, string.Join("; ", m_Problems));
            StringAssert.Contains("no PartyMember shows slot 2 of the map's Party", m_Problems[0]);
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

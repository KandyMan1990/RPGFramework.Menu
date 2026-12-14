using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>Party select's layout whole, but for a member counting everyone who has joined.</summary>
    internal sealed class WhenAPartySelectLayoutHoldsAJoinedMember
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
            VisualElement[] places = Places(3, 7);
            VisualElement[] more   = new VisualElement[places.Length + 1];

            places.CopyTo(more, 0);
            more[places.Length] = new PartyMember { Place = 0, Joined = true };

            m_Problems = m_Names.CheckPartySelect(more);
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count, string.Join("; ", m_Problems));
            StringAssert.Contains("a joined PartyMember is in party select's layout", m_Problems[0]);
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

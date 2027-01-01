using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A party menu with an entry for Order, and a member for only two of the map's three slots.</summary>
    internal sealed class WhenOrderCannotReachASlot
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
        public void ThenTheSlotIsReported()
        {
            List<string> problems = m_Names.CheckOrder(new PartyMember { Place = 0 }, new PartyMember { Place = 1 });

            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
            StringAssert.Contains("no PartyMember shows slot 2 of the map's Party, so Order", problems[0]);
        }

        [Test]
        public void ThenAReserveMemberDoesNotShowIt()
        {
            List<string> problems = m_Names.CheckOrder(new PartyMember { Place = 0 }, new PartyMember { Place = 1 }, new PartyMember { Place = 2, Reserve = true });

            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
        }

        [Test]
        public void ThenALayoutWithEverySlotIsAccepted()
        {
            List<string> problems = m_Names.CheckOrder(new PartyMember { Place = 0 }, new PartyMember { Place = 1 }, new PartyMember { Place = 2 });

            Assert.IsEmpty(problems);
        }
    }
}

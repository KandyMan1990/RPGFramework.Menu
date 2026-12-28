using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>A member's statuses given two: Poison, with an icon, then Silence, with none.</summary>
    internal sealed class WhenAMemberHasStatuses
    {
        private const string SHEET   = "Statuses";
        private const ulong  POISON  = 11;
        private const ulong  SILENCE = 22;

        private Texture2D m_Texture;
        private Sprite    m_Icon;

        [SetUp]
        public void SetUp()
        {
            m_Texture = new Texture2D(4, 4);
            m_Icon    = Sprite.Create(m_Texture, new Rect(0, 0, 4, 4), Vector2.zero);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Icon);
            Object.DestroyImmediate(m_Texture);
        }

        [Test]
        public void ThenEachIsShownInOrder()
        {
            PartyMemberStatuses statuses = Given(null);

            Assert.AreEqual(2, statuses.childCount);
            Assert.AreEqual(m_Icon, IconOf(statuses, 0).sprite);
            Assert.IsNull(IconOf(statuses, 1).sprite);
        }

        [Test]
        public void ThenOneWithNoIconLeavesNoGap()
        {
            PartyMemberStatuses statuses = Given(null);

            Assert.AreEqual(DisplayStyle.None, IconOf(statuses, 1).style.display.value);
        }

        [Test]
        public void ThenIconsAloneShowNoName()
        {
            Assert.IsNull(Given(null).Q<Label>());
        }

        [Test]
        public void ThenTheirNamesAreInTheSheet()
        {
            List<Label> names = Given(SHEET).Query<Label>().ToList();

            Assert.AreEqual(2, names.Count);
            Assert.AreEqual(POISON, TextOf(names[0]).Hash);
            Assert.AreEqual(SILENCE, TextOf(names[1]).Hash);
            Assert.AreEqual(SHEET, TextOf(names[1]).Sheet);
        }

        [Test]
        public void ThenOneCuredIsShownNoMore()
        {
            PartyMemberStatuses statuses = Given(null);

            statuses.HideFrom(1);

            Assert.AreEqual(DisplayStyle.Flex, statuses[0].style.display.value);
            Assert.AreEqual(DisplayStyle.None, statuses[1].style.display.value);
        }

        private PartyMemberStatuses Given(string sheet)
        {
            PartyMemberStatuses statuses = new PartyMemberStatuses { Sheet = sheet };

            statuses.Show(0, m_Icon, POISON);
            statuses.Show(1, null, SILENCE);
            statuses.HideFrom(2);

            return statuses;
        }

        private static Image IconOf(PartyMemberStatuses statuses, int index) => statuses[index].Q<Image>();

        private static DynamicLocalisedText TextOf(Label name) => (DynamicLocalisedText)name.GetBinding("text");
    }
}

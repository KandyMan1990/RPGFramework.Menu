using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// Party select's places, each a <see cref="PartyMember" /> of the layout: each party's slots a column, the reserve's
    /// the last, up and down moving within one and left and right crossing to where the cursor last was on the next.
    /// </summary>
    internal sealed class PartySelectMenuUI : MenuUI<IPartySelectMenuUI>, IPartySelectMenuUI
    {
        event Action<int> IPartySelectMenuUI.OnPlaceChosen
        {
            add => m_OnPlaceChosen += value;
            remove => m_OnPlaceChosen -= value;
        }

        int IPartySelectMenuUI.ReservePlaces => m_Reserve.Length;

#if UNITY_EDITOR
        int IPartySelectMenuUI.Parties => m_Parties.Length;
#endif

        private const string MARKED_CLASS = "rpg-marked";
        private const string EMPTY_CLASS  = "rpg-empty";
        private const string LOCKED_CLASS = "rpg-locked";

        // The root's, with how many parties are shown after it.
        private const string PARTIES_CLASS = "rpg-parties-";

        private event Action<int> m_OnPlaceChosen;

        private readonly ICharacterDatabase m_Characters;
        private readonly IStatusDatabase    m_Statuses;
        private readonly IPartyStore        m_Party;

        // The layout's members: each party's by slot, and the reserve's by place.
        private PartyMember[][] m_Parties;
        private PartyMember[]   m_Reserve;

        // Those shown by place: the slots of each party shown, then the reserve's places.
        private PartyMember[] m_Places;
        private SavePreview   m_Playthrough;
        private int[]         m_Records;
        private int           m_Picked;

        public PartySelectMenuUI(IMenuUIProvider      uiProvider,
                                 ILocalisationService localisationService,
                                 IMarkupService       markupService,
                                 ICharacterDatabase   characters,
                                 IStatusDatabase      statuses,
                                 IPartyStore          party) : base(uiProvider, localisationService, markupService)
        {
            m_Characters  = characters;
            m_Statuses    = statuses;
            m_Party       = party;
            m_Parties     = Array.Empty<PartyMember[]>();
            m_Reserve     = Array.Empty<PartyMember>();
            m_Places      = Array.Empty<PartyMember>();
            m_Playthrough = null;
            m_Records     = Array.Empty<int>();
            m_Picked      = -1;
        }

        // Every place takes the cursor, empty or not, and choosing one is a place rather than a member chosen. Nothing is
        // shown until the menu hands it the places, as it enters.
        protected override void HookupUI()
        {
            int parties = 1;
            int reserve = 0;

            m_Places      = Array.Empty<PartyMember>();
            m_Playthrough = null;
            m_Records     = Array.Empty<int>();
            m_Picked      = -1;

            for (int i = 0; i < m_Members.Length; i++)
            {
                if (m_Members[i].Reserve)
                {
                    reserve++;
                }
                else
                {
                    parties = math.max(parties, m_Members[i].Party + 1);
                }
            }

            m_Parties = new PartyMember[parties][];
            m_Reserve = new PartyMember[reserve];

            for (int i = 0; i < parties; i++)
            {
                m_Parties[i] = new PartyMember[m_Party.PartySize];
            }

            for (int i = 0; i < m_Members.Length; i++)
            {
                PartyMember   member = m_Members[i];
                PartyMember[] column = member.Reserve ? m_Reserve : m_Parties[member.Party];

                column[member.Place] = member;
                member.focusable     = true;

                m_Selection.RegisterChosen(member, () => m_OnPlaceChosen?.Invoke(Array.IndexOf(m_Places, member)));
            }
        }

        protected override VisualElement GetDefaultFocusedElement() => m_Parties[0][0];

        protected override void LocaliseUI()
        {
            if (m_Playthrough == null)
            {
                return;
            }

            for (int place = 0; place < m_Places.Length; place++)
            {
                PartyMember member = m_Places[place];
                int         record = m_Records[place];

                member.ShowRecord(m_Playthrough, record, m_Characters, m_Statuses, m_LocalisationService);
                member.EnableInClassList(EMPTY_CLASS, record < 0);
                member.EnableInClassList(LOCKED_CLASS, member.Reserve && record >= 0 && m_Playthrough.Read<byte>(PartyPaths.Locked(record)) != 0);
                member.EnableInClassList(MARKED_CLASS, place == m_Picked);
            }
        }

        void IPartySelectMenuUI.ShowPlaces(SavePreview playthrough, int[] records, int picked)
        {
            m_Playthrough = playthrough;
            m_Records     = records;
            m_Picked      = picked;

            Localise();
        }

        void IPartySelectMenuUI.ShowParties(int parties)
        {
            int             size    = m_Party.PartySize;
            PartyMember[][] columns = new PartyMember[m_Reserve.Length > 0 ? parties + 1 : parties][];

            m_Places = new PartyMember[parties * size + m_Reserve.Length];

            for (int i = 0; i < m_Parties.Length; i++)
            {
                bool shown = i < parties;

                m_UIInstance.EnableInClassList($"{PARTIES_CLASS}{i + 1}", i + 1 == parties);

                for (int slot = 0; slot < size; slot++)
                {
                    m_Parties[i][slot].focusable     = shown;
                    m_Parties[i][slot].style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
                }

                if (shown)
                {
                    columns[i] = m_Parties[i];
                    m_Parties[i].CopyTo(m_Places, i * size);
                }
            }

            if (m_Reserve.Length > 0)
            {
                columns[parties] = m_Reserve;
                m_Reserve.CopyTo(m_Places, parties * size);
            }

            Link(columns);
        }

        // Each a wrapping column; crossing lands where the cursor last was on the next one, first on its first place.
        private void Link(PartyMember[][] columns)
        {
            for (int i = 0; i < columns.Length; i++)
            {
                m_Selection.LinkColumn(columns[i], true);
            }

            for (int i = 1; i < columns.Length; i++)
            {
                LinkBeside(columns[i - 1], columns[i]);
            }
        }

        private void LinkBeside(PartyMember[] left, PartyMember[] right)
        {
            CrossFrom(left,  NavigationMoveEvent.Direction.Right, right[0]);
            CrossFrom(right, NavigationMoveEvent.Direction.Left,  left[0]);

            for (int i = 0; i < left.Length; i++)
            {
                PartyMember member = left[i];

                member.RegisterCallback<FocusInEvent>(_ => CrossFrom(right, NavigationMoveEvent.Direction.Left, member));
            }

            for (int i = 0; i < right.Length; i++)
            {
                PartyMember member = right[i];

                member.RegisterCallback<FocusInEvent>(_ => CrossFrom(left, NavigationMoveEvent.Direction.Right, member));
            }
        }

        private void CrossFrom(PartyMember[] side, NavigationMoveEvent.Direction direction, PartyMember to)
        {
            for (int i = 0; i < side.Length; i++)
            {
                m_Selection.SetNeighbour(side[i], direction, to);
            }
        }
    }
}

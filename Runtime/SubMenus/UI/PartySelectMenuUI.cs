using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// Party select's places, each a <see cref="PartyMember" /> of the layout: the party's slots a column, the reserve's
    /// another, up and down moving within one and left and right crossing to where the cursor last was on the other.
    /// </summary>
    internal sealed class PartySelectMenuUI : MenuUI<IPartySelectMenuUI>, IPartySelectMenuUI
    {
        event Action<int> IPartySelectMenuUI.OnPlaceChosen
        {
            add => m_OnPlaceChosen += value;
            remove => m_OnPlaceChosen -= value;
        }

        int IPartySelectMenuUI.ReservePlaces => m_ReservePlaces;

        private const string MARKED_CLASS = "rpg-marked";
        private const string EMPTY_CLASS  = "rpg-empty";
        private const string LOCKED_CLASS = "rpg-locked";

        private event Action<int> m_OnPlaceChosen;

        private readonly ICharacterDatabase m_Characters;
        private readonly IStatusDatabase    m_Statuses;
        private readonly IPartyStore        m_Party;

        // The layout's members by place: the party's slots, then the reserve's places.
        private PartyMember[] m_Places;
        private int           m_ReservePlaces;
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
            m_Characters    = characters;
            m_Statuses      = statuses;
            m_Party         = party;
            m_Places        = Array.Empty<PartyMember>();
            m_ReservePlaces = 0;
            m_Playthrough   = null;
            m_Records       = Array.Empty<int>();
            m_Picked        = -1;
        }

        // Every place takes the cursor, empty or not, and choosing one is a place rather than a member chosen. Nothing is
        // shown until the menu hands it the places, as it enters.
        protected override void HookupUI()
        {
            int partySize = m_Party.PartySize;

            m_Playthrough   = null;
            m_Records       = Array.Empty<int>();
            m_Picked        = -1;
            m_ReservePlaces = 0;

            for (int i = 0; i < m_Members.Length; i++)
            {
                if (m_Members[i].Reserve)
                {
                    m_ReservePlaces++;
                }
            }

            PartyMember[] party   = new PartyMember[partySize];
            PartyMember[] reserve = new PartyMember[m_ReservePlaces];

            m_Places = new PartyMember[partySize + m_ReservePlaces];

            for (int i = 0; i < m_Members.Length; i++)
            {
                PartyMember member = m_Members[i];
                int         place  = member.Reserve ? partySize + member.Place : member.Place;

                if (member.Reserve)
                {
                    reserve[member.Place] = member;
                }
                else
                {
                    party[member.Place] = member;
                }

                m_Places[place]  = member;
                member.focusable = true;

                m_Selection.RegisterChosen(member, () => m_OnPlaceChosen?.Invoke(place));
            }

            LinkSides(party, reserve);
        }

        protected override VisualElement GetDefaultFocusedElement() => m_Places.Length > 0 ? m_Places[0] : null;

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
                member.EnableInClassList(LOCKED_CLASS, record >= 0 && m_Playthrough.Read<byte>(PartyPaths.Locked(record)) != 0);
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

        // Each side a wrapping column; crossing lands where the cursor last was on the other side, first on its first place.
        private void LinkSides(PartyMember[] party, PartyMember[] reserve)
        {
            m_Selection.LinkColumn(party, true);
            m_Selection.LinkColumn(reserve, true);

            if (party.Length == 0 || reserve.Length == 0)
            {
                return;
            }

            CrossFrom(party, NavigationMoveEvent.Direction.Right, reserve[0]);
            CrossFrom(reserve, NavigationMoveEvent.Direction.Left, party[0]);

            for (int i = 0; i < party.Length; i++)
            {
                PartyMember member = party[i];

                member.RegisterCallback<FocusInEvent>(_ => CrossFrom(reserve, NavigationMoveEvent.Direction.Left, member));
            }

            for (int i = 0; i < reserve.Length; i++)
            {
                PartyMember member = reserve[i];

                member.RegisterCallback<FocusInEvent>(_ => CrossFrom(party, NavigationMoveEvent.Direction.Right, member));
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

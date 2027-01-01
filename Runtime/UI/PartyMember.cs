using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// One member of the party, of everyone who has joined, or of those who have joined outside the party, holding the
    /// <see cref="IPartyMemberElement" />s that show them: in a save slot, from the save; in a menu, from the playthrough. In the Shop menu, its
    /// <see cref="PartyMemberNumberChange" />s show what the piece the cursor is on would change. Hidden while there is no
    /// one at its place, keeping its place in the layout.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMember : VisualElement
    {
        /// <summary>
        /// Which member it shows, 0 the first: a party slot, in the party's order, with <see cref="Joined" /> the n-th member who
        /// has joined, or with <see cref="Reserve" /> the n-th who has joined and is in no slot. Somebody in a party that
        /// waits is counted by neither.
        /// </summary>
        // Not "slot", which UXML keeps for a template's slots and never passes to the element.
        [UxmlAttribute]
        public int Place { get; set; }

        /// <summary>
        /// Whether <see cref="Place" /> counts everyone who has joined, in or out of the party, in roster order, rather
        /// than the party's slots.
        /// </summary>
        [UxmlAttribute]
        public bool Joined { get; set; }

        /// <summary>
        /// Whether <see cref="Place" /> counts those who have joined and are in none of the party's slots, in roster order:
        /// the reserve.
        /// </summary>
        [UxmlAttribute]
        public bool Reserve { get; set; }

        /// <summary>
        /// In party select's layout, which of the parties it shows the slot is of, 0 the first, or the party being played
        /// where that alone is shown. Every other menu shows the party being played.
        /// </summary>
        [UxmlAttribute]
        public int Party { get; set; }

        /// <summary>Whether <see cref="Place" /> is one of the party's slots.</summary>
        internal bool ShowsSlot => !Joined && !Reserve;

        /// <summary>The roster record of the member it last showed; -1 for no one.</summary>
        internal int Record { get; private set; }

        /// <summary>The character of the member it last showed, as its name's hash; zero for no one.</summary>
        internal ulong Character { get; private set; }

        private readonly PartyMemberElements m_Elements;

        public PartyMember()
        {
            m_Elements = new PartyMemberElements(this);
            Record     = -1;
            Character  = 0;
        }

        /// <summary>
        /// Shows its member of <paramref name="values" />, a save's or the playthrough's, counted through the party's
        /// slots and the roster's records as <paramref name="party" /> sizes them.
        /// </summary>
        internal void Show(SavePreview values, IPartyStore party, ICharacterDatabase characters, IStatusDatabase statuses, ILocalisationService localisation)
        {
            Show(values, null, party, characters, statuses, localisation);
        }

        /// <summary>Shows its member as they are, and as <paramref name="trial" /> has them: null for no change tried.</summary>
        internal void Show(SavePreview values, SavePreview trial, IPartyStore party, ICharacterDatabase characters, IStatusDatabase statuses, ILocalisationService localisation)
        {
            int record = Joined ? JoinedRecord(values, party, false) : Reserve ? JoinedRecord(values, party, true) : SlotRecord(values, Place);

            Record           = record;
            Character        = CharacterIn(values, record);
            style.visibility = record < 0 ? Visibility.Hidden : Visibility.Visible;

            m_Elements.Show(values, trial, record, characters, statuses, localisation);
        }

        /// <summary>
        /// Shows roster record <paramref name="record" /> of <paramref name="values" />, whatever its place says, and stays
        /// shown with no one, -1, as party select shows its places in an order of its own.
        /// </summary>
        internal void ShowRecord(SavePreview values, int record, ICharacterDatabase characters, IStatusDatabase statuses, ILocalisationService localisation)
        {
            Record           = record;
            Character        = CharacterIn(values, record);
            style.visibility = Visibility.Visible;

            m_Elements.Show(values, null, record, characters, statuses, localisation);
        }

        private static ulong CharacterIn(SavePreview values, int record)
        {
            return record < 0 ? 0 : values.Read<ulong>(PartyPaths.Character(record));
        }

        private static int SlotRecord(SavePreview values, int slot)
        {
            byte stored = values.Read<byte>(PartyPaths.Slot(slot));

            return stored == CoreVariables.EMPTY_PARTY_SLOT ? -1 : stored;
        }

        // The Place-th record whose character has joined and is in no party that waits, outside the party's slots only for
        // the reserve; -1 where fewer have.
        private int JoinedRecord(SavePreview values, IPartyStore party, bool outsideParty)
        {
            int played = values.Read<byte>(CoreVariables.ACTIVE_PARTY);
            int joined = 0;

            for (int record = 0; record < party.RosterSize; record++)
            {
                if (values.Read<byte>(PartyPaths.Joined(record)) == 0 || IsWaiting(values, party, played, record) || outsideParty && InParty(values, party, record))
                {
                    continue;
                }

                if (joined == Place)
                {
                    return record;
                }

                joined++;
            }

            return -1;
        }

        // In a party other than the one played, whose own record is not read while it is out.
        private static bool IsWaiting(SavePreview values, IPartyStore party, int played, int record)
        {
            for (int number = 0; number < party.PartyCount; number++)
            {
                for (int slot = 0; number != played && slot < party.PartySize; slot++)
                {
                    if (values.Read<byte>(PartyPaths.WaitingSlot(number, slot)) == record)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool InParty(SavePreview values, IPartyStore party, int record)
        {
            for (int slot = 0; slot < party.PartySize; slot++)
            {
                if (SlotRecord(values, slot) == record)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

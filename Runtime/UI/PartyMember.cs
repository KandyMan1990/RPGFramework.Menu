using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// One member of the party, or of everyone who has joined, holding the <see cref="IPartyMemberElement" />s that show
    /// them: in a save slot, from the save; in a menu, from the playthrough. In the Shop menu, its
    /// <see cref="PartyMemberNumberChange" />s show what the piece the cursor is on would change. Hidden while there is no
    /// one at its place, keeping its place in the layout.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMember : VisualElement
    {
        /// <summary>
        /// Which member it shows, 0 the first: a party slot, 0 the leader, or with <see cref="Joined" /> the n-th member
        /// who has joined.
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

        /// <summary>The roster record of the member it last showed; -1 for no one.</summary>
        internal int Record { get; private set; }

        private readonly PartyMemberElements m_Elements;

        public PartyMember()
        {
            m_Elements = new PartyMemberElements(this);
            Record     = -1;
        }

        /// <summary>
        /// Shows its member of <paramref name="values" />, a save's or the playthrough's; a joined member is counted
        /// through the roster's <paramref name="rosterSize" /> records.
        /// </summary>
        internal void Show(SavePreview values, int rosterSize, ICharacterDatabase characters, ILocalisationService localisation)
        {
            Show(values, null, rosterSize, characters, localisation);
        }

        /// <summary>Shows its member as they are, and as <paramref name="trial" /> has them: null for no change tried.</summary>
        internal void Show(SavePreview values, SavePreview trial, int rosterSize, ICharacterDatabase characters, ILocalisationService localisation)
        {
            int record = Joined ? JoinedRecord(values, rosterSize) : SlotRecord(values);

            Record           = record;
            style.visibility = record < 0 ? Visibility.Hidden : Visibility.Visible;

            m_Elements.Show(values, trial, record, characters, localisation);
        }

        private int SlotRecord(SavePreview values)
        {
            byte stored = values.Read<byte>(PartyPaths.Slot(Place));

            return stored == CoreVariables.EMPTY_PARTY_SLOT ? -1 : stored;
        }

        // The Place-th record whose character has joined; -1 where fewer have.
        private int JoinedRecord(SavePreview values, int rosterSize)
        {
            int joined = 0;

            for (int record = 0; record < rosterSize; record++)
            {
                if (values.Read<byte>(PartyPaths.Joined(record)) == 0)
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
    }
}

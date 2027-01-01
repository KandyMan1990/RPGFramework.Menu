using RPGFramework.Core.Memory;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The paths of the party's variables, as scripts write them and a save's preview reads them: a party slot, a field
    /// of a roster record, and what it wears.
    /// </summary>
    internal static class PartyPaths
    {
        /// <summary>The roster record a party slot holds: <c>Party[2]</c>.</summary>
        internal static string Slot(int slot) => VariablePath.Element(CoreVariables.PARTY, slot);

        /// <summary>The roster record a slot of a party waiting holds: <c>Parties[1].Members[2]</c>.</summary>
        internal static string WaitingSlot(int party, int slot)
        {
            string members = VariablePath.Field(CoreVariables.PARTIES, party, CoreVariables.PARTY_MEMBERS);

            return VariablePath.Element(members, slot);
        }

        /// <summary>A field of a roster record: <c>Roster[3].Level</c>.</summary>
        internal static string RosterField(int record, string field) => VariablePath.Field(CoreVariables.ROSTER, record, field);

        /// <summary>The character a roster record holds, as the hash of their name: <c>Roster[3].Character</c>.</summary>
        internal static string Character(int record) => RosterField(record, CoreVariables.ROSTER_CHARACTER);

        /// <summary>Whether a roster record's character has joined: <c>Roster[3].Joined</c>.</summary>
        internal static string Joined(int record) => RosterField(record, CoreVariables.ROSTER_JOINED);

        /// <summary>Whether party select keeps a roster record's character where they are: <c>Roster[3].Locked</c>.</summary>
        internal static string Locked(int record) => RosterField(record, CoreVariables.ROSTER_LOCKED);

        /// <summary>What a roster record wears in a slot, as the hash of the piece's name: <c>Roster[3].Equipment[1]</c>.</summary>
        internal static string Equipment(int record, int slot)
        {
            string field = VariablePath.Element(CoreVariables.ROSTER_EQUIPMENT, slot);

            return RosterField(record, field);
        }
    }
}

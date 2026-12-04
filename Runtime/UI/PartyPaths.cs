using RPGFramework.Core.Memory;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The paths of the party's variables, as scripts write them and a save's preview reads them: a party slot, and a
    /// field of a roster record.
    /// </summary>
    internal static class PartyPaths
    {
        /// <summary>The roster record a party slot holds: <c>Party[2]</c>.</summary>
        internal static string Slot(int slot) => VariablePath.Element(CoreVariables.PARTY, slot);

        /// <summary>A field of a roster record: <c>Roster[3].Level</c>.</summary>
        internal static string RosterField(int record, string field) => VariablePath.Field(CoreVariables.ROSTER, record, field);

        /// <summary>The character a roster record holds, as the hash of their name: <c>Roster[3].Character</c>.</summary>
        internal static string Character(int record) => RosterField(record, CoreVariables.ROSTER_CHARACTER);

        /// <summary>Whether a roster record's character has joined: <c>Roster[3].Joined</c>.</summary>
        internal static string Joined(int record) => RosterField(record, CoreVariables.ROSTER_JOINED);
    }
}

using RPGFramework.Core.Databases;

namespace RPGFramework.Menu
{
    /// <summary>One row of the Codex menu's list: an entry of the category it lists, or a place not yet known.</summary>
    public readonly struct CodexRow
    {
        /// <summary>The entry, shown only where the row is not <see cref="Locked" />.</summary>
        public CodexEntryDefinition Entry { get; }

        /// <summary>The entry's state now.</summary>
        public byte State { get; }

        /// <summary>Its place in its category, counting from 1.</summary>
        public int Number { get; }

        /// <summary>Whether the entry is not yet known, the row showing its number alone.</summary>
        public bool Locked { get; }

        internal CodexRow(CodexEntryDefinition entry, byte state, int number, bool locked)
        {
            Entry  = entry;
            State  = state;
            Number = number;
            Locked = locked;
        }
    }
}

using System.Collections.Generic;
using RPGFramework.Core.Databases;

namespace RPGFramework.Menu
{
    /// <summary>
    /// One of the codex's entries as the Codex menu shows it now, on a row of its list or on the page being read, or a
    /// place in a category not yet known.
    /// </summary>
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

        /// <summary>
        /// Those of the entry's paragraphs shown now, in order: its state among theirs, their variables all holding and,
        /// for a link, the entry it leads to known; none where the row is <see cref="Locked" />.
        /// </summary>
        public IReadOnlyList<CodexParagraph> Paragraphs { get; }

        /// <summary>The name's hash of the tutorial belonging to the entry; 0 for none, or where the row is <see cref="Locked" />.</summary>
        internal ulong Tutorial { get; }

        internal CodexRow(CodexEntryDefinition entry, byte state, int number, bool locked, CodexParagraph[] paragraphs, ulong tutorial)
        {
            Entry      = entry;
            State      = state;
            Number     = number;
            Locked     = locked;
            Paragraphs = paragraphs;
            Tutorial   = tutorial;
        }
    }
}

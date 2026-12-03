using System;
using RPGFramework.Core.Databases;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Which of the party's items an Item menu's entry lists, by kind: only the slots holding one of its kinds, or every
    /// slot but those, empty ones included — every slot where it names none.
    /// </summary>
    public readonly struct ItemListKinds
    {
        private readonly ulong[] m_Kinds;
        private readonly bool    m_Only;

        /// <param name="kinds">The kinds named, each the hash of its name.</param>
        /// <param name="only">Whether it lists only the slots holding them, rather than every slot but those.</param>
        internal ItemListKinds(ulong[] kinds, bool only)
        {
            m_Kinds = kinds;
            m_Only  = only;
        }

        /// <summary>
        /// Whether it lists a slot holding <paramref name="item" />, zero for an empty slot. An item the database does not
        /// hold is of no kind.
        /// </summary>
        internal bool Lists(ulong item, IItemDatabase items)
        {
            if (item == 0)
            {
                return !m_Only;
            }

            bool named = items.TryGetDefinition(item, out ItemDefinition definition) && Array.IndexOf(m_Kinds, definition.Kind) >= 0;

            return named == m_Only;
        }
    }
}

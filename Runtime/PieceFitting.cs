using RPGFramework.Core.Databases;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu
{
    /// <summary>
    /// A piece of equipment a shop sells, tried on the party's members before it is theirs: the slot each would wear it
    /// in, if any, and how it would leave them.
    /// </summary>
    internal sealed class PieceFitting
    {
        internal const int NO_SLOT = -1;

        private readonly IEquipService      m_EquipService;
        private readonly IEquipmentStore    m_Worn;
        private readonly IEquipmentDatabase m_Equipment;

        internal PieceFitting(IEquipService equipService, IEquipmentStore worn, IEquipmentDatabase equipment)
        {
            m_EquipService = equipService;
            m_Worn         = worn;
            m_Equipment    = equipment;
        }

        /// <summary>
        /// The slot the member in this roster record would wear the piece in: the first they have empty, or else the
        /// first; <see cref="NO_SLOT" /> where they can wear it in none.
        /// </summary>
        internal int FindSlot(int record, ulong piece)
        {
            int slots = m_Equipment.Slots.Count;
            int first = NO_SLOT;

            for (int slot = 0; slot < slots; slot++)
            {
                if (!m_EquipService.CanWear(m_Equipment, record, slot, piece))
                {
                    continue;
                }

                if (m_Worn.GetEquipped(record, slot) == 0)
                {
                    return slot;
                }

                if (first == NO_SLOT)
                {
                    first = slot;
                }
            }

            return first;
        }

        /// <summary>The playthrough as it would be with the member wearing the piece; null where they cannot.</summary>
        internal SavePreview Try(int record, ulong piece)
        {
            int slot = FindSlot(record, piece);

            return slot == NO_SLOT ? null : m_EquipService.Preview(record, slot, piece);
        }
    }
}

using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.SaveData;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>One member able to wear anything in the slots a test gives, and no one else anything; the slot last tried is kept.</summary>
    internal sealed class FakeEquipService : IEquipService
    {
        private readonly int   m_Wearer;
        private readonly int[] m_Slots;

        /// <summary>The slot a piece was last tried in; -1 for none.</summary>
        internal int Tried { get; private set; }

        internal FakeEquipService(int wearer, params int[] slots)
        {
            m_Wearer = wearer;
            m_Slots  = slots;
            Tried    = -1;
        }

        bool IEquipService.CanWear(IEquipmentDatabase equipment, int record, int slot, ulong piece) => record == m_Wearer && Array.IndexOf(m_Slots, slot) >= 0;

        SavePreview IEquipService.Preview(int record, int slot, ulong piece)
        {
            Tried = slot;

            return null;
        }

        bool IEquipService.CanEquip(IEquipmentDatabase equipment, int record, int slot, ulong piece) => throw new NotSupportedException();

        bool IEquipService.Equip(IEquipmentDatabase equipment, int record, int slot, ulong piece) => throw new NotSupportedException();

        bool IEquipService.CanRemove(IEquipmentDatabase equipment, int record, int slot) => throw new NotSupportedException();

        bool IEquipService.Remove(IEquipmentDatabase equipment, int record, int slot) => throw new NotSupportedException();

        bool IEquipService.CanRemoveAll(IEquipmentDatabase equipment, int record) => throw new NotSupportedException();

        bool IEquipService.RemoveAll(IEquipmentDatabase equipment, int record) => throw new NotSupportedException();

        void IEquipService.TakeOffEverything(int record) => throw new NotSupportedException();

        int IEquipService.CountWorn(ulong piece) => throw new NotSupportedException();

        void IEquipService.TakeAway(ulong piece, int count) => throw new NotSupportedException();
    }
}

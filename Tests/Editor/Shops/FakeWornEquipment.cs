using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>What every member wears, a piece a slot, 0 for an empty one, and a database with that many slots, only their count read.</summary>
    internal sealed class FakeWornEquipment : IEquipmentStore, IEquipmentDatabase
    {
        private readonly ulong[]               m_Worn;
        private readonly EquipSlotDefinition[] m_Slots;

        internal FakeWornEquipment(params ulong[] worn)
        {
            m_Worn  = worn;
            m_Slots = new EquipSlotDefinition[worn.Length];
        }

        int IEquipmentStore.SlotCount => m_Worn.Length;

        ulong IEquipmentStore.GetEquipped(int record, int slot) => m_Worn[slot];

        void IEquipmentStore.SetEquipped(int record, int slot, ulong piece) => throw new NotSupportedException();

        IReadOnlyList<EquipSlotDefinition> IEquipmentDatabase.Slots => m_Slots;

        string[] IEquipmentDatabase.SheetNames => throw new NotSupportedException();

        bool IEquipmentDatabase.TryGetDefinition(ulong piece, out EquipmentDefinition definition) => throw new NotSupportedException();

        Sprite IEquipmentDatabase.GetKindIcon(ulong kind) => throw new NotSupportedException();

        void IDisposable.Dispose()
        {
        }
    }
}

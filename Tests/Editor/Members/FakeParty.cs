using System;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>
    /// A party as a test sets it: the record in each slot, -1 for an empty one, who has joined and who is locked; a slot
    /// written changes <see cref="Slots" />.
    /// </summary>
    internal sealed class FakeParty : IPartyStore
    {
        private readonly int[]  m_Slots;
        private readonly bool[] m_Joined;
        private readonly bool[] m_Locked;

        internal FakeParty(int[] slots, bool[] joined) : this(slots, joined, new bool[joined.Length])
        {
        }

        internal FakeParty(int[] slots, bool[] joined, bool[] locked)
        {
            m_Slots  = slots;
            m_Joined = joined;
            m_Locked = locked;
        }

        /// <summary>The record in each slot, as last written.</summary>
        internal int[] Slots => m_Slots;

        int IPartyStore.PartySize => m_Slots.Length;

        int IPartyStore.RosterSize => m_Joined.Length;

        int IPartyStore.GetRecordInSlot(int slot) => m_Slots[slot];

        bool IPartyStore.HasJoined(int record) => m_Joined[record];

        bool IPartyStore.IsLocked(int record) => m_Locked[record];

        ulong IPartyStore.GetCharacter(int record) => throw new NotSupportedException();

        int IPartyStore.FindRecord(ulong character) => throw new NotSupportedException();

        int IPartyStore.FindSlot(ulong character) => throw new NotSupportedException();

        void IPartyStore.AddToParty(ulong character) => throw new NotSupportedException();

        void IPartyStore.RemoveFromParty(ulong character) => throw new NotSupportedException();

        void IPartyStore.SetParty(ulong[] characters) => throw new NotSupportedException();

        void IPartyStore.SetRecordInSlot(int slot, int record) => m_Slots[slot] = record;

        void IPartyStore.SetJoined(ulong character, bool joined) => throw new NotSupportedException();

        void IPartyStore.SetLocked(ulong character, bool locked) => throw new NotSupportedException();
    }
}

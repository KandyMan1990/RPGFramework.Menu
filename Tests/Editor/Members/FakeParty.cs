using System;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>A party as a test sets it: the record in each slot, -1 for an empty one, and who has joined.</summary>
    internal sealed class FakeParty : IPartyStore
    {
        private readonly int[]  m_Slots;
        private readonly bool[] m_Joined;

        internal FakeParty(int[] slots, bool[] joined)
        {
            m_Slots  = slots;
            m_Joined = joined;
        }

        int IPartyStore.PartySize => m_Slots.Length;

        int IPartyStore.RosterSize => m_Joined.Length;

        int IPartyStore.GetRecordInSlot(int slot) => m_Slots[slot];

        bool IPartyStore.HasJoined(int record) => m_Joined[record];

        ulong IPartyStore.GetCharacter(int record) => throw new NotSupportedException();

        int IPartyStore.FindRecord(ulong character) => throw new NotSupportedException();

        int IPartyStore.FindSlot(ulong character) => throw new NotSupportedException();

        void IPartyStore.AddToParty(ulong character) => throw new NotSupportedException();

        void IPartyStore.RemoveFromParty(ulong character) => throw new NotSupportedException();

        void IPartyStore.SetParty(ulong[] characters) => throw new NotSupportedException();

        void IPartyStore.SetJoined(ulong character, bool joined) => throw new NotSupportedException();
    }
}

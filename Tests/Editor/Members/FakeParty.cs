using System;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu.Tests.Members
{
    /// <summary>
    /// A party as a test sets it: the record in each slot, -1 for an empty one, who has joined and who is locked; a slot
    /// written changes <see cref="Slots" />, or the array given for a party waiting. Any parties waiting are numbered from 1.
    /// </summary>
    internal sealed class FakeParty : IPartyStore
    {
        private readonly int[]  m_Slots;
        private readonly bool[] m_Joined;
        private readonly bool[] m_Locked;

        private readonly int[][] m_Waiting;

        internal FakeParty(int[] slots, bool[] joined) : this(slots, joined, new bool[joined.Length])
        {
        }

        internal FakeParty(int[] slots, bool[] joined, bool[] locked, params int[][] waiting)
        {
            m_Slots   = slots;
            m_Joined  = joined;
            m_Locked  = locked;
            m_Waiting = waiting;
        }

        /// <summary>The record in each slot, as last written.</summary>
        internal int[] Slots => m_Slots;

        int IPartyStore.PartySize => m_Slots.Length;

        int IPartyStore.RosterSize => m_Joined.Length;

        int IPartyStore.GetRecordInSlot(int slot) => m_Slots[slot];

        int IPartyStore.PartyCount => 1 + m_Waiting.Length;

        int IPartyStore.ActiveParty => 0;

        bool IPartyStore.IsSwitchEnabled => false;

        int IPartyStore.GetRecordInSlot(int party, int slot) => PartyAt(party)[slot];

        int IPartyStore.GetRecordInLine(int party, int place) => throw new NotSupportedException();

        int IPartyStore.GetPartyOf(int record)
        {
            for (int party = 0; party <= m_Waiting.Length; party++)
            {
                if (Array.IndexOf(PartyAt(party), record) >= 0)
                {
                    return party;
                }
            }

            return -1;
        }

        bool IPartyStore.HasJoined(int record) => m_Joined[record];

        bool IPartyStore.IsLocked(int record) => m_Locked[record];

        ulong IPartyStore.GetCharacter(int record) => throw new NotSupportedException();

        int IPartyStore.FindRecord(ulong character) => throw new NotSupportedException();

        int IPartyStore.FindSlot(ulong character) => throw new NotSupportedException();

        void IPartyStore.AddToParty(ulong character) => throw new NotSupportedException();

        void IPartyStore.RemoveFromParty(ulong character) => throw new NotSupportedException();

        void IPartyStore.SetParty(ulong[] characters) => throw new NotSupportedException();

        void IPartyStore.SetParty(int party, ulong[] characters) => throw new NotSupportedException();

        void IPartyStore.PlayParty(int party) => throw new NotSupportedException();

        void IPartyStore.RejoinParties() => throw new NotSupportedException();

        void IPartyStore.SetRecordInSlot(int party, int slot, int record) => PartyAt(party)[slot] = record;

        void IPartyStore.SetJoined(ulong character, bool joined) => throw new NotSupportedException();

        void IPartyStore.SetLocked(ulong character, bool locked) => throw new NotSupportedException();

        void IPartyStore.SetLeader(ulong character) => throw new NotSupportedException();

        private int[] PartyAt(int party) => party == 0 ? m_Slots : m_Waiting[party - 1];
    }
}

using System;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu
{
    /// <summary>
    /// The roster records a menu moves between, in order: the party's in slot order, empty slots left out, then, with
    /// the reserve, every character who has joined outside the party, in roster order. Moving wraps round.
    /// </summary>
    internal sealed class MemberOrder
    {
        private readonly int[] m_Records;

        internal MemberOrder(IPartyStore party, bool includesReserve)
        {
            int count = 0;

            for (int slot = 0; slot < party.PartySize; slot++)
            {
                if (party.GetRecordInSlot(slot) >= 0)
                {
                    count++;
                }
            }

            if (includesReserve)
            {
                for (int record = 0; record < party.RosterSize; record++)
                {
                    if (IsReserve(party, record))
                    {
                        count++;
                    }
                }
            }

            m_Records = new int[count];

            int place = 0;

            for (int slot = 0; slot < party.PartySize; slot++)
            {
                int record = party.GetRecordInSlot(slot);

                if (record >= 0)
                {
                    m_Records[place++] = record;
                }
            }

            if (includesReserve)
            {
                for (int record = 0; record < party.RosterSize; record++)
                {
                    if (IsReserve(party, record))
                    {
                        m_Records[place++] = record;
                    }
                }
            }
        }

        /// <summary>How many members there are to move between.</summary>
        internal int Count => m_Records.Length;

        /// <summary>The roster record at a place in the order.</summary>
        internal int RecordAt(int place) => m_Records[place];

        /// <summary>The place of a roster record in the order; -1 for one it does not hold.</summary>
        internal int PlaceOf(int record) => Array.IndexOf(m_Records, record);

        /// <summary>The place after <paramref name="place" />, the first after the last.</summary>
        internal int Next(int place) => (place + 1) % m_Records.Length;

        /// <summary>The place before <paramref name="place" />, the last before the first.</summary>
        internal int Previous(int place) => (place + m_Records.Length - 1) % m_Records.Length;

        private static bool IsReserve(IPartyStore party, int record)
        {
            if (!party.HasJoined(record))
            {
                return false;
            }

            for (int slot = 0; slot < party.PartySize; slot++)
            {
                if (party.GetRecordInSlot(slot) == record)
                {
                    return false;
                }
            }

            return true;
        }
    }
}

using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Party select's places as the player arranges them: the slots of each party shown, in order, then the reserve's,
    /// everyone who has joined and is in no party in roster order, and empty places after them. Two places chosen in turn
    /// change places, a member or an empty place alike, but a locked member never leaves the party they are in, nor the
    /// reserve; the place picked, chosen again, is put back. The parties are written only when asked. Order, on the party
    /// menu, is the same with no reserve.
    /// </summary>
    internal sealed class PartySelection
    {
        private readonly IPartyStore    m_Party;
        private readonly IHitPointStore m_HitPoints;
        private readonly int[]          m_Parties;
        private readonly int[]          m_Records;

        private int m_Picked;

        /// <param name="party">The party and roster it is made from and written to.</param>
        /// <param name="hitPoints">Whose HP says who is knocked out.</param>
        /// <param name="parties">How many parties are shown, from the first; 0 for the one being played alone.</param>
        /// <param name="reservePlaces">How many places the reserve has.</param>
        internal PartySelection(IPartyStore party, IHitPointStore hitPoints, int parties, int reservePlaces)
        {
            m_Party     = party;
            m_HitPoints = hitPoints;
            m_Parties   = new int[math.max(parties, 1)];
            m_Records   = new int[m_Parties.Length * party.PartySize + reservePlaces];
            m_Picked    = -1;

            int place = 0;

            for (int i = 0; i < m_Parties.Length; i++)
            {
                m_Parties[i] = parties == 0 ? party.ActiveParty : i;

                for (int slot = 0; slot < party.PartySize; slot++)
                {
                    m_Records[place++] = party.GetRecordInSlot(m_Parties[i], slot);
                }
            }

            for (int record = 0; record < party.RosterSize && place < m_Records.Length; record++)
            {
                if (party.HasJoined(record) && party.GetPartyOf(record) < 0)
                {
                    m_Records[place++] = record;
                }
            }

            while (place < m_Records.Length)
            {
                m_Records[place++] = -1;
            }
        }

        /// <summary>Whether party select is offered: while the game allows it, and two have joined to choose from.</summary>
        internal static bool IsOffered(IPartyStore party, IPartySelectStore policy)
        {
            if (!policy.IsPartySelectEnabled)
            {
                return false;
            }

            int joined = 0;

            for (int record = 0; record < party.RosterSize && joined < 2; record++)
            {
                if (party.HasJoined(record) && !IsWaiting(party, record))
                {
                    joined++;
                }
            }

            return joined == 2;
        }

        // In a party other than the one being played, and so out of the player's reach.
        private static bool IsWaiting(IPartyStore party, int record)
        {
            int number = party.GetPartyOf(record);

            return number >= 0 && number != party.ActiveParty;
        }

        /// <summary>How many places there are, the slots of the parties shown and the reserve's.</summary>
        internal int PlaceCount => m_Records.Length;

        /// <summary>The place picked to change with the next one chosen; -1 for none.</summary>
        internal int Picked => m_Picked;

        /// <summary>The roster record at a place; -1 for an empty one.</summary>
        internal int RecordAt(int place) => m_Records[place];

        /// <summary>
        /// Picks a place, or with one picked has the two change places, the place picked itself putting it back; false
        /// where it is refused: a locked member would go from one party to another, or into or out of the reserve.
        /// </summary>
        internal bool Choose(int place)
        {
            if (place == m_Picked)
            {
                m_Picked = -1;
                return true;
            }

            if (m_Picked < 0)
            {
                m_Picked = place;
                return true;
            }

            if (PartyAt(place) != PartyAt(m_Picked) && (IsLocked(place) || IsLocked(m_Picked)))
            {
                return false;
            }

            int record = m_Records[m_Picked];

            m_Records[m_Picked] = m_Records[place];
            m_Records[place]    = record;
            m_Picked            = -1;

            return true;
        }

        /// <summary>Puts back the place picked; false with none picked.</summary>
        internal bool PutBack()
        {
            if (m_Picked < 0)
            {
                return false;
            }

            m_Picked = -1;

            return true;
        }

        /// <summary>
        /// Whether the parties may be left as they are now: each with a leader and someone not knocked out, and no slot of
        /// any empty that a member of the reserve could fill, unless a party <paramref name="mayBeShort" />.
        /// </summary>
        internal bool CanLeave(bool mayBeShort)
        {
            for (int i = 0; i < m_Parties.Length; i++)
            {
                if (m_Records[i * m_Party.PartySize] < 0 || !AnyoneStands(i))
                {
                    return false;
                }
            }

            return mayBeShort || !HasEmptySlot() || !AnyoneCouldFill();
        }

        /// <summary>Writes the slots of the parties shown as the places hold them.</summary>
        internal void Write()
        {
            for (int place = 0; place < FirstReservePlace; place++)
            {
                m_Party.SetRecordInSlot(m_Parties[place / m_Party.PartySize], place % m_Party.PartySize, m_Records[place]);
            }
        }

        private int FirstReservePlace => m_Parties.Length * m_Party.PartySize;

        // Which of the parties shown a place is in; -1 for the reserve.
        private int PartyAt(int place) => place < FirstReservePlace ? place / m_Party.PartySize : -1;

        private bool IsLocked(int place)
        {
            int record = m_Records[place];

            return record >= 0 && m_Party.IsLocked(record);
        }

        private bool AnyoneStands(int shown)
        {
            for (int slot = 0; slot < m_Party.PartySize; slot++)
            {
                int record = m_Records[shown * m_Party.PartySize + slot];

                if (record >= 0 && m_HitPoints.GetHitPoints(record) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasEmptySlot()
        {
            for (int place = 0; place < FirstReservePlace; place++)
            {
                if (m_Records[place] < 0)
                {
                    return true;
                }
            }

            return false;
        }

        private bool AnyoneCouldFill()
        {
            for (int place = FirstReservePlace; place < m_Records.Length; place++)
            {
                if (m_Records[place] >= 0 && !IsLocked(place))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

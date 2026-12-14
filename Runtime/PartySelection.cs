using RPGFramework.Core.Store;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Party select's places as the player arranges them: the party's slots first, in order, then the reserve's, everyone
    /// who has joined outside the party in roster order and empty places after them. Two places chosen in turn change
    /// places, a member or an empty place alike, but a locked member never moves; the place picked, chosen again, is put
    /// back. The party is written only as the player leaves.
    /// </summary>
    internal sealed class PartySelection
    {
        private readonly IPartyStore    m_Party;
        private readonly IHitPointStore m_HitPoints;
        private readonly int[]          m_Records;

        private int m_Picked;

        /// <param name="party">The party and roster it is made from and written to.</param>
        /// <param name="hitPoints">Whose HP says who is knocked out.</param>
        /// <param name="reservePlaces">How many places the reserve has.</param>
        internal PartySelection(IPartyStore party, IHitPointStore hitPoints, int reservePlaces)
        {
            m_Party     = party;
            m_HitPoints = hitPoints;
            m_Records   = new int[party.PartySize + reservePlaces];
            m_Picked    = -1;

            for (int slot = 0; slot < party.PartySize; slot++)
            {
                m_Records[slot] = party.GetRecordInSlot(slot);
            }

            int place = party.PartySize;

            for (int record = 0; record < party.RosterSize && place < m_Records.Length; record++)
            {
                if (party.HasJoined(record) && !InParty(record))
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
                if (party.HasJoined(record))
                {
                    joined++;
                }
            }

            return joined == 2;
        }

        /// <summary>How many places there are, the party's slots and the reserve's.</summary>
        internal int PlaceCount => m_Records.Length;

        /// <summary>The place picked to change with the next one chosen; -1 for none.</summary>
        internal int Picked => m_Picked;

        /// <summary>The roster record at a place; -1 for an empty one.</summary>
        internal int RecordAt(int place) => m_Records[place];

        /// <summary>
        /// Picks a place, or with one picked has the two change places, the place picked itself putting it back; false
        /// where it is refused: a place holding a locked member, who would move.
        /// </summary>
        internal bool Choose(int place)
        {
            if (place == m_Picked)
            {
                m_Picked = -1;
                return true;
            }

            if (IsLocked(place))
            {
                return false;
            }

            if (m_Picked < 0)
            {
                m_Picked = place;
                return true;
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
        /// Whether the party may be left as it is now: a leader, someone in the party not knocked out, and no slot empty
        /// that a member of the reserve could fill, unless the party <paramref name="mayBeShort" />.
        /// </summary>
        internal bool CanLeave(bool mayBeShort)
        {
            if (m_Records[0] < 0 || !AnyoneStands())
            {
                return false;
            }

            return mayBeShort || !HasEmptySlot() || !AnyoneCouldFill();
        }

        /// <summary>Writes the party's slots as the places hold them.</summary>
        internal void Write()
        {
            for (int slot = 0; slot < m_Party.PartySize; slot++)
            {
                m_Party.SetRecordInSlot(slot, m_Records[slot]);
            }
        }

        private bool IsLocked(int place)
        {
            int record = m_Records[place];

            return record >= 0 && m_Party.IsLocked(record);
        }

        private bool InParty(int record)
        {
            for (int slot = 0; slot < m_Party.PartySize; slot++)
            {
                if (m_Records[slot] == record)
                {
                    return true;
                }
            }

            return false;
        }

        private bool AnyoneStands()
        {
            for (int slot = 0; slot < m_Party.PartySize; slot++)
            {
                if (m_Records[slot] >= 0 && m_HitPoints.GetHitPoints(m_Records[slot]) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasEmptySlot()
        {
            for (int slot = 0; slot < m_Party.PartySize; slot++)
            {
                if (m_Records[slot] < 0)
                {
                    return true;
                }
            }

            return false;
        }

        private bool AnyoneCouldFill()
        {
            for (int place = m_Party.PartySize; place < m_Records.Length; place++)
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

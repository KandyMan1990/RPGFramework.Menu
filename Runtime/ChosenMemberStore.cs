namespace RPGFramework.Menu
{
    /// <summary>
    /// The party member chosen for the menu an entry opens, written as the entry is chosen and read by the menu it
    /// opens, such as the Status menu: the member's roster record, or -1 when the entry chose none.
    /// </summary>
    public interface IChosenMemberStore
    {
        /// <summary>The roster record of the member chosen; -1 for none.</summary>
        int Record { get; }

        /// <summary>Sets the member chosen, by their roster record; -1 for none.</summary>
        void Set(int record);
    }

    internal sealed class ChosenMemberStore : IChosenMemberStore
    {
        private int m_Record;

        public ChosenMemberStore()
        {
            m_Record = -1;
        }

        int IChosenMemberStore.Record => m_Record;

        void IChosenMemberStore.Set(int record) => m_Record = record;
    }
}

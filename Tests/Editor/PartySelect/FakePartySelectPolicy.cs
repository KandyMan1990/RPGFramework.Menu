using System;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>Whether party select is allowed, as a test sets it.</summary>
    internal sealed class FakePartySelectPolicy : IPartySelectStore
    {
        private readonly bool m_Enabled;

        internal FakePartySelectPolicy(bool enabled)
        {
            m_Enabled = enabled;
        }

        bool IPartySelectStore.IsPartySelectEnabled => m_Enabled;

        bool IPartySelectStore.PartyMayBeShort => throw new NotSupportedException();

        void IPartySelectStore.SetPartySelectEnabled(bool enabled) => throw new NotSupportedException();

        void IPartySelectStore.ResetPartySelectEnabled() => throw new NotSupportedException();
    }
}

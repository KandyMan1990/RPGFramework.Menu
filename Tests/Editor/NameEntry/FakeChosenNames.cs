using System;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>The name last kept, and whether a name was cleared.</summary>
    internal sealed class FakeChosenNames : IChosenNameStore
    {
        internal ulong Character { get; private set; }

        internal string Kept { get; private set; }

        internal bool Cleared { get; private set; }

        int IChosenNameStore.MaximumBytes => throw new NotSupportedException();

        bool IChosenNameStore.TryGetName(ulong character, out string name) => throw new NotSupportedException();

        void IChosenNameStore.SetName(ulong character, string name)
        {
            Character = character;
            Kept      = name;
        }

        void IChosenNameStore.ClearName(ulong character)
        {
            Character = character;
            Cleared   = true;
        }
    }
}

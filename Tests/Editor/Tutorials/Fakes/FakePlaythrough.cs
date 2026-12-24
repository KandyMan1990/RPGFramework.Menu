using System.Collections.Generic;
using RPGFramework.Core.SaveData;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>Writes to the game's log when the playthrough is put aside, and for which save, and when it is put back.</summary>
    internal sealed class FakePlaythrough : IPlaythroughAsideService
    {
        private readonly List<string> m_Log;

        internal FakePlaythrough(List<string> log)
        {
            m_Log = log;
        }

        void IPlaythroughAsideService.PutAside(byte[] save) => m_Log.Add($"aside for a save of {save.Length}");

        void IPlaythroughAsideService.PutBack() => m_Log.Add("put back");
    }
}

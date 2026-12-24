using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>Every wait over at once, written to the game's log.</summary>
    internal sealed class FakeTutorialClock : ITutorialClock
    {
        private readonly List<string> m_Log;

        internal FakeTutorialClock(List<string> log)
        {
            m_Log = log;
        }

        Task ITutorialClock.WaitAsync(float seconds, CancellationToken close)
        {
            close.ThrowIfCancellationRequested();

            m_Log.Add($"{seconds.ToString(CultureInfo.InvariantCulture)} seconds");

            return Task.CompletedTask;
        }
    }
}

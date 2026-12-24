using System.Threading;
using System.Threading.Tasks;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>The time between a tutorial's presses.</summary>
    internal interface ITutorialClock
    {
        /// <summary>Waits, a frame at the least; cancelled when <paramref name="close" /> is.</summary>
        Task WaitAsync(float seconds, CancellationToken close);
    }
}

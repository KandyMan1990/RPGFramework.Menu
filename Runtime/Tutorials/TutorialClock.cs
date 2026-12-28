using System.Threading;
using System.Threading.Tasks;
using RPGFramework.Core.PlayerLoop;
using UnityEngine;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>Counts real time, as the field under the menus holds the game's still.</summary>
    internal sealed class TutorialClock : ITutorialClock
    {
        async Task ITutorialClock.WaitAsync(float seconds, CancellationToken close)
        {
            float left = seconds;

            do
            {
                await Awaitable.NextFrameAsync(close);

                left -= FrameTime.Unscaled;
            }
            while (left > 0f);
        }
    }
}

using System.Threading;
using System.Threading.Tasks;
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

                left -= Time.unscaledDeltaTime;
            }
            while (left > 0f);
        }
    }
}

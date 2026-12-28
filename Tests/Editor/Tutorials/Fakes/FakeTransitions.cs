using System.Threading.Tasks;
using RPGFramework.Core.Transitions;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>Covers and reveals at once, counting each, or holds a cover until it is let go.</summary>
    internal sealed class FakeTransitions : ITransitionService, IMenuTransitionConfig
    {
        private TaskCompletionSource<bool> m_Held;

        /// <summary>How many times the menus have asked for the screen to be covered.</summary>
        internal int Covers { get; private set; }

        /// <summary>How many times the screen has cleared.</summary>
        internal int Reveals { get; private set; }

        /// <summary>Has every cover from now wait for <see cref="LetGo" />.</summary>
        internal void Hold()
        {
            m_Held = new TaskCompletionSource<bool>();
        }

        internal void LetGo()
        {
            TaskCompletionSource<bool> held = m_Held;

            m_Held = null;
            held.SetResult(true);
        }

        bool IMenuTransitionConfig.Covers => true;

        ulong IMenuTransitionConfig.Cover => 0;

        ulong IMenuTransitionConfig.Reveal => 0;

        Task ITransitionService.CoverAsync(ulong transition)
        {
            Covers++;

            return m_Held == null ? Task.CompletedTask : m_Held.Task;
        }

        Task<bool> ITransitionService.RevealAsync(ulong transition)
        {
            Reveals++;

            return Task.FromResult(true);
        }

        float ITransitionService.CoverSeconds(ulong transition) => 0f;
    }
}

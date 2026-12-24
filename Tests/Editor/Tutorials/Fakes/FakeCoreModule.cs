using System;
using System.Threading.Tasks;
using RPGFramework.Core;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>Keeps the outcome the menus left with.</summary>
    internal sealed class FakeCoreModule : ICoreModule
    {
        /// <summary>What the menus reported as they left; 0 while they are open.</summary>
        internal byte Outcome { get; private set; }

        Task ICoreModule.StartAsync() => throw new NotSupportedException();

        Task ICoreModule.RequestModuleChangeAsync(byte outcome)
        {
            Outcome = outcome;

            return Task.CompletedTask;
        }
    }
}

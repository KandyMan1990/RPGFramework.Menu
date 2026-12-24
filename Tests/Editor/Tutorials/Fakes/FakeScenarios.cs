using System;
using RPGFramework.Core.Editor;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>A project of one scenario, <see cref="NAME" />, whose save is <see cref="Save" />.</summary>
    internal sealed class FakeScenarios : IScenarioLibrary
    {
        internal const string NAME = "Mid Game";

        internal byte[] Save { get; } = { 1, 2, 3, 4 };

        Type IScenarioLibrary.AssetType => throw new NotSupportedException();

        string[] IScenarioLibrary.FindNames() => new[] { NAME };

        bool IScenarioLibrary.TryWriteSave(string name, out byte[] save)
        {
            save = name == NAME ? Save : null;

            return name == NAME;
        }

        bool IScenarioLibrary.TryCapture(string name, byte[] save) => throw new NotSupportedException();
    }
}

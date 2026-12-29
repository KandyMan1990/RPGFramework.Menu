using System.Threading.Tasks;
using RPGFramework.Core.Databases;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>The portraits of a game with no characters.</summary>
    internal sealed class FakePortraits : ICharacterPortraitLoader
    {
        Task ICharacterPortraitLoader.LoadAsync() => Task.CompletedTask;

        void ICharacterPortraitLoader.Release()
        {
        }
    }
}

using RPGFramework.Core.Audio;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>A game with no system sounds.</summary>
    internal sealed class FakeSystemSounds : ISystemSoundConfig
    {
        ulong ISystemSoundConfig.Cursor => 0;

        ulong ISystemSoundConfig.Confirm => 0;

        ulong ISystemSoundConfig.Cancel => 0;

        ulong ISystemSoundConfig.Error => 0;

        ulong ISystemSoundConfig.NewGame => 0;

        ulong ISystemSoundConfig.LoadGame => 0;

        ulong ISystemSoundConfig.SaveGame => 0;
    }
}

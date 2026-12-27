using RPGFramework.DI;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>A menu scene's installer as a game writes its own: an asset the scene names, holding the UI provider.</summary>
    internal sealed class InstallerWithProvider : SceneInstallerBase
    {
        [SerializeField]
        private MenuUIProvider m_Provider;

        public override void InstallBindings(IDIContainer container)
        {
        }
    }
}

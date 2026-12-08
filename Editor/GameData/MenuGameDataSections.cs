using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    internal sealed class MenuUIProviderSection : IGameDataSection
    {
        private const string TITLE = "Menu UI Provider";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 50;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(MenuUIProvider), TITLE);
        }
    }

    internal sealed class MenuTransitionConfigSection : IGameDataSection
    {
        private const string TITLE = "Menu Transition Config";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 60;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(MenuTransitionConfig), TITLE);
        }
    }
}

using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class BeginMenuUI : MenuUI<IBeginMenuUI>, IBeginMenuUI
    {
        private const string VERSION_LABEL = "VersionLabel";

        [LayoutElement(VERSION_LABEL)]
        private Label m_VersionLabel;

        public BeginMenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService, IMarkupService markupService)
            : base(uiProvider, localisationService, markupService)
        {
        }

#if ENABLE_RPG_FRAMEWORK_DEBUG
        // Added in code, so a game's layout holds nothing for it: before Quit's entry, or after the last without one.
        protected override void AddEntries()
        {
            MenuEntry quit = m_UIInstance.Query<MenuEntry>().Where(entry => entry.Command == nameof(IBeginMenu.Quit)).First();
            MenuEntry last = m_UIInstance.Query<MenuEntry>().Last();
            MenuEntry room = new MenuEntry { name = "DebugRoomBtn", text = "Debug Room", Command = nameof(IDebugBeginMenu.DebugRoom) };

            if (quit != null)
            {
                quit.parent.Insert(quit.parent.IndexOf(quit), room);
            }
            else if (last != null)
            {
                last.parent.Insert(last.parent.IndexOf(last) + 1, room);
            }
        }
#endif

        protected override void HookupUI()
        {
            m_VersionLabel = m_UIInstance.Q<Label>(VERSION_LABEL);

            m_VersionLabel.text = $"v{Application.version}";
        }
    }
}

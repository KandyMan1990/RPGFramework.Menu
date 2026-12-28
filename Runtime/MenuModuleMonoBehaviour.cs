using RPGFramework.Core;
using RPGFramework.DI;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.Spoils;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
#endif

namespace RPGFramework.Menu
{
    [RequireComponent(typeof(PanelRenderer))]
    internal sealed class MenuModuleMonoBehaviour : MonoBehaviour, IModuleBindings
    {
        [SerializeField]
        [Tooltip("How the victory screens count, and their sounds")]
        private SpoilsConfig m_SpoilsConfig;

#if UNITY_EDITOR
        private IDIResolver m_Resolver;

        private void Reset()
        {
            m_SpoilsConfig = SpoilsConfig.LoadDefault();
        }

        /// <summary>Authoring only. Whether a menu is on screen with the player's input, for a tutorial to be played over.</summary>
        internal bool CanRehearse
        {
            get
            {
                MenuModule menus = m_Resolver?.Resolve<IMenuModule>() as MenuModule;

                return menus != null && menus.WaitsForThePlayer;
            }
        }

        /// <summary>
        /// Authoring only. Plays one of <paramref name="tutorials" />, by its name's hash, over the menu on screen, whether the
        /// file holds it or not.
        /// </summary>
        internal void Rehearse(ITutorialDatabase tutorials, ulong tutorial)
        {
            TutorialDatabaseLoader loader = m_Resolver.Resolve<ITutorialDatabaseLoader>() as TutorialDatabaseLoader;

            loader.Rehearse(tutorials);

            m_Resolver.Resolve<IMenuArgsStore>().Set(new MenuArgs(MenuIds.Tutorial, tutorial));
            m_Resolver.Resolve<IMenuModule>().PushMenu(MenuIds.Tutorial).FireAndForget();
        }
#endif

        void IModuleBindings.Bind(IDIContainer sceneContainer)
        {
#if UNITY_EDITOR
            m_Resolver = sceneContainer as IDIResolver;
#endif

            sceneContainer.BindSingletonFromInstance(m_SpoilsConfig);

            sceneContainer.BindTransientIfNotRegistered<IBeginMenu, BeginMenu>();
            sceneContainer.BindTransientIfNotRegistered<IBeginMenuUI, BeginMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IConfigMenu, ConfigMenu>();
            sceneContainer.BindTransientIfNotRegistered<IConfigMenuUI, ConfigMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<ILanguageMenu, LanguageMenu>();
            sceneContainer.BindTransientIfNotRegistered<ILanguageMenuUI, LanguageMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IControlsMenu, ControlsMenu>();
            sceneContainer.BindTransientIfNotRegistered<IControlsMenuUI, ControlsMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IPartyMenu, PartyMenu>();
            sceneContainer.BindTransientIfNotRegistered<IPartyMenuUI, PartyMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<ISaveMenu, SaveMenu>();
            sceneContainer.BindTransientIfNotRegistered<ILoadMenu, LoadMenu>();
            sceneContainer.BindTransientIfNotRegistered<ISaveSlotMenuUI, SaveSlotMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IStatusMenu, StatusMenu>();
            sceneContainer.BindTransientIfNotRegistered<IStatusMenuUI, StatusMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IPartySelectMenu, PartySelectMenu>();
            sceneContainer.BindTransientIfNotRegistered<IPartySelectMenuUI, PartySelectMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<INameEntryMenu, NameEntryMenu>();
            sceneContainer.BindTransientIfNotRegistered<INameEntryMenuUI, NameEntryMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IItemMenu, ItemMenu>();
            sceneContainer.BindTransientIfNotRegistered<IItemMenuUI, ItemMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IMagicMenu, MagicMenu>();
            sceneContainer.BindTransientIfNotRegistered<IMagicMenuUI, MagicMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IEquipMenu, EquipMenu>();
            sceneContainer.BindTransientIfNotRegistered<IEquipMenuUI, EquipMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<IShopMenu, ShopMenu>();
            sceneContainer.BindTransientIfNotRegistered<IShopMenuUI, ShopMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<ICodexMenu, CodexMenu>();
            sceneContainer.BindTransientIfNotRegistered<ICodexMenuUI, CodexMenuUI>();
            sceneContainer.BindTransientIfNotRegistered<ISpoilsMenu, SpoilsMenu>();
            sceneContainer.BindTransientIfNotRegistered<ISpoilsMenuUI, SpoilsMenuUI>();

            sceneContainer.BindTransientIfNotRegistered<ITutorialMenu, TutorialMenu>();
            sceneContainer.BindTransientIfNotRegistered<ITutorialWords, TutorialWords>();
            sceneContainer.BindSingletonIfNotRegistered<ITutorialClock, TutorialClock>();
            sceneContainer.BindSingletonIfNotRegistered<ITutorialDatabaseLoader, TutorialDatabaseLoader>();

            sceneContainer.BindSingletonIfNotRegistered<IChosenMemberStore, ChosenMemberStore>();
            sceneContainer.BindSingletonIfNotRegistered<IMenuDatabase, MenuDatabase>();
            sceneContainer.BindSingletonIfNotRegistered<IMenuModule, MenuModule>();
        }
    }
}

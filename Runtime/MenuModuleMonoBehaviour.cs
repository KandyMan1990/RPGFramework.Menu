using RPGFramework.Core;
using RPGFramework.DI;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.SubMenus.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu
{
    [RequireComponent(typeof(PanelRenderer))]
    internal sealed class MenuModuleMonoBehaviour : MonoBehaviour, IModuleBindings
    {
        void IModuleBindings.Bind(IDIContainer sceneContainer)
        {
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

            sceneContainer.BindSingletonIfNotRegistered<IChosenMemberStore, ChosenMemberStore>();
            sceneContainer.BindSingletonIfNotRegistered<IMenuDatabase, MenuDatabase>();
            sceneContainer.BindSingletonIfNotRegistered<IMenuModule, MenuModule>();
        }
    }
}

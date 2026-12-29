using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Transitions;
using RPGFramework.DI;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.Menu.Tutorials;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace RPGFramework.Menu
{
    internal sealed class MenuModule : IMenuModule, ITutorialStage
    {
        private readonly ICoreModule              m_CoreModule;
        private readonly IDIResolver              m_DIResolver;
        private readonly ITransitionService       m_Transitions;
        private readonly IMenuTransitionConfig    m_TransitionConfig;
        private readonly IMenuArgsStore           m_MenuArgsStore;
        private readonly IMenuDatabase            m_MenuDatabase;
        private readonly IModuleScene             m_ModuleScene;
        private readonly ICharacterPortraitLoader m_Portraits;
        private readonly IMenuModule              m_MenuModule;
        private readonly Stack<IMenu>             m_Menus;

        private byte          m_RequestedOutcome;
        private InputAdapter  m_InputAdapter;
        private VisualElement m_UIContainer;

        // How many changes are under way, as a menu opened may open another as it enters: only the last to end reveals.
        private int m_Changes;

        // The tutorial playing, somewhere in the stack; null for none.
        private ITutorialMenu m_Tutorial;

#if UNITY_EDITOR
        private bool m_WaitsForThePlayer;
#endif

        public MenuModule(ICoreModule              coreModule,
                          IDIResolver              diResolver,
                          ITransitionService       transitions,
                          IMenuTransitionConfig    transitionConfig,
                          IMenuArgsStore           menuArgsStore,
                          IMenuDatabase            menuDatabase,
                          IModuleScene             moduleScene,
                          ICharacterPortraitLoader portraits)
        {
            m_CoreModule       = coreModule;
            m_DIResolver       = diResolver;
            m_Transitions      = transitions;
            m_TransitionConfig = transitionConfig;
            m_MenuArgsStore    = menuArgsStore;
            m_MenuDatabase     = menuDatabase;
            m_ModuleScene      = moduleScene;
            m_Portraits        = portraits;
            m_MenuModule       = this;
            m_Menus            = new Stack<IMenu>();
            m_Changes          = 0;
            m_Tutorial         = null;

#if UNITY_EDITOR
            m_WaitsForThePlayer = false;
#endif
        }

#if UNITY_EDITOR
        /// <summary>Authoring only. Whether a menu is on screen with the player's input, no tutorial playing.</summary>
        internal bool WaitsForThePlayer => m_WaitsForThePlayer;
#endif

        // Core reveals the module once it has entered, so the menus pushed as it enters — the title's language menu on a
        // first launch among them — open under the cover rather than revealing themselves.
        async Task IModule.OnEnterAsync(byte entry)
        {
            m_InputAdapter = m_ModuleScene.Find<InputAdapter>();
            m_DIResolver.InjectInto(m_InputAdapter);

            m_UIContainer = await m_ModuleScene.FindUIRootAsync();

#if UNITY_EDITOR
            MenuDatabaseCheck.Log(m_MenuDatabase, m_DIResolver.Resolve<IMenuUIProvider>());
#endif

            await m_Portraits.LoadAsync();

            MenuArgs args = m_MenuArgsStore.Args;

            m_Changes++;

            await m_MenuModule.PushMenu(args.MenuId);

            m_Changes--;
        }

        async Task IModule.OnExitAsync()
        {
            TakeInput();

            await ExitAllAsync();

            m_Portraits.Release();
        }

        Task IModule.OnSuspendAsync()
        {
            TakeInput();

            return Task.CompletedTask;
        }

        Task IModule.OnResumeAsync()
        {
            return Task.CompletedTask;
        }

        void IModule.OnRevealed()
        {
            GiveInput();
        }

        // Every menu change covers the screen, swaps the menus and reveals them, as the config says, with no input from
        // the moment it starts until it is revealed: a press during the change would start another.
        async Task IMenuModule.PushMenu(ulong menuId)
        {
#if UNITY_EDITOR
            if (m_Tutorial != null && TutorialMenus.IsRefused(menuId, out string refused))
            {
                Debug.LogError($"{nameof(MenuModule)}::{nameof(IMenuModule.PushMenu)} The tutorial playing opens {refused}, which writes the game's files or leaves the menus, so it was not opened: no tutorial can");
                return;
            }
#endif

            await BeginChangeAsync();

            Type  menuToPushType = m_MenuDatabase.GetMenuType(menuId);
            IMenu newMenu        = (IMenu)m_DIResolver.Resolve(menuToPushType);

            if (m_Menus.TryPeek(out IMenu menu))
            {
                await menu.OnSuspendAsync(newMenu.HidePreviousUIOnSuspend);
            }

            m_Menus.Push(newMenu);
            m_Tutorial ??= newMenu as ITutorialMenu;

            await newMenu.OnEnterAsync(m_UIContainer, menuId);

            await EndChangeAsync();
        }

        async Task IMenuModule.PopMenu()
        {
            await BeginChangeAsync();
            await ExitTopAsync();

            // The menu a tutorial opened has closed, so it is over, in the same change: it has no screen to go back to.
            if (m_Tutorial != null && m_Menus.Peek() == m_Tutorial)
            {
#if UNITY_EDITOR
                m_Tutorial.OnMenusGone();
#endif
                await ExitTopAsync();
            }

            await ResumeTopAsync();
        }

        IMenu ITutorialStage.Top => m_Menus.Peek();

        Task ITutorialStage.CloseTutorialAsync()
        {
            return CloseTutorialAsync();
        }

        private async Task CloseTutorialAsync()
        {
            await BeginChangeAsync();

            while (m_Tutorial != null)
            {
                await ExitTopAsync();
            }

            await ResumeTopAsync();
        }

        private async Task ResumeTopAsync()
        {
            if (!m_Menus.TryPeek(out IMenu newMenu))
            {
                LeaveModule(m_RequestedOutcome != 0 ? m_RequestedOutcome : MenuOutcomes.CLOSED);
                return;
            }

            await newMenu.OnResumeAsync();

            // A menu leaving the module, as a new game or a load does, leaves with the screen already out.
            if (m_RequestedOutcome != 0)
            {
                LeaveModule(m_RequestedOutcome);
                return;
            }

            await EndChangeAsync();
        }

        // Every menu exits under the cover, so what is revealed is the module beneath, for the change that follows to cover
        // again with a transition of its own: the transition service skips a cover while the screen is already covered.
        // Nothing a tutorial does leaves the menus, as the save it plays on is not the player's, so there it ends instead.
        async Task IMenuModule.LeaveUncovered(byte outcome)
        {
            if (m_Tutorial != null)
            {
#if UNITY_EDITOR
                m_Tutorial.OnMenusGone();
#endif
                await CloseTutorialAsync();

                return;
            }

            await BeginChangeAsync();
            await ExitAllAsync();
            await RevealAsync();

            LeaveModule(outcome);
        }

        // Core covers what is on screen, then exits this module, which closes its menus. None is opened while a tutorial plays,
        // as no tutorial opens a menu that leaves so.
        void IMenuModule.LeaveShown(byte outcome)
        {
            TakeInput();
            LeaveModule(outcome);
        }

        private async Task BeginChangeAsync()
        {
            m_Changes++;

            TakeInput();

            // One made within another finds the screen covered already, or, as the module enters, is Core's to cover.
            if (m_Changes == 1)
            {
                await CoverAsync();
            }
        }

        private async Task EndChangeAsync()
        {
            m_Changes--;

            if (m_Changes > 0)
            {
                return;
            }

            await RevealAsync();

            GiveInput();
        }

        private async Task ExitTopAsync()
        {
            IMenu menu = m_Menus.Pop();

            await menu.OnExitAsync();

            if (menu == m_Tutorial)
            {
                m_Tutorial = null;
            }
        }

        private async Task ExitAllAsync()
        {
            while (m_Menus.Count > 0)
            {
                await ExitTopAsync();
            }
        }

        private void TakeInput()
        {
            m_InputAdapter.Disable();
            SetTopMenuInputEnabled(false);

#if UNITY_EDITOR
            m_WaitsForThePlayer = false;
#endif

            m_Tutorial?.OnChanging();
        }

        // While a tutorial plays, the menu on top gets no input but the tutorial's own presses.
        private void GiveInput()
        {
            if (m_Tutorial == null)
            {
                SetTopMenuInputEnabled(true);
                m_InputAdapter.Enable();

#if UNITY_EDITOR
                m_WaitsForThePlayer = true;
#endif
            }
            else
            {
                m_InputAdapter.Enable();
                m_Tutorial.OnSettled(this);
            }
        }

        private Task CoverAsync()
        {
            Task covering = m_TransitionConfig.Covers ? m_Transitions.CoverAsync(m_TransitionConfig.Cover) : Task.CompletedTask;

            return covering;
        }

        private Task RevealAsync()
        {
            Task revealing = m_TransitionConfig.Covers ? m_Transitions.RevealAsync(m_TransitionConfig.Reveal) : Task.CompletedTask;

            return revealing;
        }

        // The top when the change ends, not the menu it pushed: a menu may open another as it enters, as the title does
        // its language menu on a first launch.
        private void SetTopMenuInputEnabled(bool enabled)
        {
            if (m_Menus.TryPeek(out IMenu top))
            {
                top.SetInputEnabled(enabled);
            }
        }

        void IMenuModule.RequestModuleChange(byte outcome)
        {
            if (m_Tutorial == null)
            {
                m_RequestedOutcome = outcome;
            }
        }

        private void LeaveModule(byte outcome)
        {
            m_RequestedOutcome = 0;
            m_Changes          = 0;

            m_CoreModule.RequestModuleChangeAsync(outcome).FireAndForget();
        }
    }
}

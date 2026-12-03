using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.SharedTypes;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus
{
    public abstract class Menu<TMenuUI> : IInputContext, IMenu where TMenuUI : IMenuUI
    {
        bool IMenu.HidePreviousUIOnSuspend => m_HidePreviousUIOnSuspend;

        protected abstract bool m_HidePreviousUIOnSuspend { get; }

        protected readonly TMenuUI            m_MenuUI;
        protected readonly IInputRouter       m_InputRouter;
        protected readonly IMenuModule        m_MenuModule;
        protected readonly ISfxPlayer         m_SfxPlayer;
        protected readonly ISystemSoundConfig m_SystemSounds;
        protected readonly IChosenMemberStore m_ChosenMember;

        private readonly IVariableMap   m_VariableMap;
        private readonly IMemoryService m_MemoryService;

        // Whether each of the UI's entries is offered, as it was last greyed: what a choice is judged by is what shows.
        private bool[] m_Offered;

        // The entry a party member is being chosen for; -1 for none.
        private int m_ChoosingFor;

        protected Menu(TMenuUI            menuUI,
                       IInputRouter       inputRouter,
                       IMenuModule        menuModule,
                       ISfxPlayer         sfxPlayer,
                       ISystemSoundConfig systemSounds,
                       IVariableMap       variableMap,
                       IMemoryService     memoryService,
                       IChosenMemberStore chosenMember)
        {
            m_MenuUI        = menuUI;
            m_InputRouter   = inputRouter;
            m_MenuModule    = menuModule;
            m_SfxPlayer     = sfxPlayer;
            m_SystemSounds  = systemSounds;
            m_VariableMap   = variableMap;
            m_MemoryService = memoryService;
            m_ChosenMember  = chosenMember;
            m_Offered       = Array.Empty<bool>();
            m_ChoosingFor   = -1;

            m_MenuUI.OnCursorMoved  += OnCursorMoved;
            m_MenuUI.OnEntriesFound += GreyEntries;
            m_MenuUI.OnEntryChosen  += OnEntryChosen;
            m_MenuUI.OnMemberChosen += OnMemberChosen;
        }

        async Task IMenu.OnEnterAsync(VisualElement parent, ulong menuId, Dictionary<string, object> args)
        {
            await OnEnterAsync(args);

            await m_MenuUI.OnEnterAsync(parent, menuId, args);

            m_InputRouter.Push(this);

            await OnEnterComplete();
        }

        async Task IMenu.OnSuspendAsync(bool hideUI)
        {
            await m_MenuUI.OnSuspendAsync(hideUI);

            await OnSuspendAsync(hideUI);
        }

        // A member chosen keeps the cursor through the cover, so it goes back to the entry only now, unseen.
        async Task IMenu.OnResumeAsync()
        {
            await OnResumeAsync();

            if (m_ChoosingFor >= 0)
            {
                EndMemberChoice();
            }

            GreyEntries();

            await m_MenuUI.OnResumeAsync();
        }

        async Task IMenu.OnExitAsync()
        {
            m_InputRouter.Pop(this);

            SetInputEnabled(false);

            await m_MenuUI.OnExitAsync();

            await OnExitAsync();
        }

        void IMenu.SetInputEnabled(bool enabled)
        {
            SetInputEnabled(enabled);
        }

        protected void SetInputEnabled(bool enabled)
        {
            m_MenuUI.SetInputEnabled(enabled);
        }

        // While a member is chosen, Cancel ends the choice and nothing else is the menu's.
        bool IInputContext.Handle(ulong action)
        {
            if (m_ChoosingFor < 0)
            {
                return HandleAction(action);
            }

            if (action == CoreActions.Cancel)
            {
                PlaySound(m_SystemSounds.Cancel);
                EndMemberChoice();
            }

            return true;
        }

        bool IInputContext.TakesMovement => true;

        private void OnCursorMoved()
        {
            PlaySound(m_SystemSounds.Cursor);
        }

        // As the menu opens and each time it resumes, as what greys an entry may have changed in a menu opened over it.
        private void GreyEntries()
        {
            IReadOnlyList<MenuChoice> entries = m_MenuUI.Entries;

            if (m_Offered.Length != entries.Count)
            {
                m_Offered = new bool[entries.Count];
            }

            for (int i = 0; i < entries.Count; i++)
            {
                MenuChoice entry   = entries[i];
                bool       offered = (entry.Opens == 0 || CanOpen(entry.Opens)) &&
                                     MenuEntryConditions.Holds(entry.When, m_VariableMap, m_MemoryService);

                m_Offered[i] = offered;
                m_MenuUI.SetEntryGreyed(i, !offered);
            }
        }

        private void OnEntryChosen(int entry)
        {
            if (!m_Offered[entry])
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            MenuChoice choice = m_MenuUI.Entries[entry];

            if (choice.ChoosesMember)
            {
                if (!m_MenuUI.ShowsAMember)
                {
                    PlaySound(m_SystemSounds.Error);
                    return;
                }

                PlaySound(m_SystemSounds.Confirm);

                m_ChoosingFor = entry;
                m_MenuUI.ChooseMember(entry);
            }
            else if (choice.Opens != 0)
            {
                PlaySound(m_SystemSounds.Confirm);
                m_ChosenMember.Set(-1);
                m_MenuModule.PushMenu(choice.Opens).FireAndForget();
            }
            else if (choice.Command != 0)
            {
                OnCommand(choice.Command, entry);
            }
        }

        // The choice stays open, the cursor on the member, while the screen covers; it ends as this menu resumes. The push
        // takes input away at once, so nothing is chosen twice.
        private void OnMemberChosen(int record)
        {
            if (m_ChoosingFor < 0)
            {
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_ChosenMember.Set(record);
            m_MenuModule.PushMenu(m_MenuUI.Entries[m_ChoosingFor].Opens).FireAndForget();
        }

        private void EndMemberChoice()
        {
            m_ChoosingFor = -1;
            m_MenuUI.EndMemberChoice();
        }

        /// <summary>
        /// Whether an entry opening the menu named by <paramref name="menuId" /> is offered now, besides any variable it
        /// names: the menu's own conditions, such as the party menu's Save needing the save flag. Asked as the menu opens
        /// and as it resumes.
        /// </summary>
        protected virtual bool CanOpen(ulong menuId)
        {
            return true;
        }

        /// <summary>
        /// An offered entry naming a command was chosen: work the menu carries out itself, playing its own sound, as the
        /// title's New Game and Quit.
        /// </summary>
        /// <param name="command">The hash of the command's name.</param>
        /// <param name="entry">
        /// The entry's place among the UI's entries, which tells apart two naming one command, as the Item menu's lists by
        /// kind do.
        /// </param>
        protected virtual void OnCommand(ulong command, int entry)
        {
        }

        /// <summary>Plays a sound, one of <see cref="m_SystemSounds" /> or the menu's own, unless it is none.</summary>
        protected void PlaySound(ulong sound)
        {
            if (sound != 0)
            {
                m_SfxPlayer.PlayAsync(sound).FireAndForget();
            }
        }

        protected virtual Task OnEnterAsync(Dictionary<string, object> args)
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnEnterComplete()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnSuspendAsync(bool hideUI)
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnResumeAsync()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnExitAsync()
        {
            return Task.CompletedTask;
        }

        /// <summary>A button action pressed, named by the hash of its name; true if this menu took it.</summary>
        protected abstract bool HandleAction(ulong action);
    }
}

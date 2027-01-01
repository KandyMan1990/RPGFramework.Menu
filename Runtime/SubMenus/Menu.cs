using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.Tutorials;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus
{
    public abstract class Menu<TMenuUI> : IInputContext, IMenu, ICursorMenu where TMenuUI : IMenuUI
    {
        bool IMenu.HidePreviousUIOnSuspend => m_HidePreviousUIOnSuspend;

        protected abstract bool m_HidePreviousUIOnSuspend { get; }

        protected readonly TMenuUI            m_MenuUI;
        protected readonly IInputRouter       m_InputRouter;
        protected readonly IMenuModule        m_MenuModule;
        protected readonly ISfxPlayer         m_SfxPlayer;
        protected readonly ISystemSoundConfig m_SystemSounds;
        protected readonly IChosenMemberStore m_ChosenMember;

        private protected readonly IVariableMap   m_VariableMap;
        private protected readonly IMemoryService m_MemoryService;

        // Whether each of the UI's entries is offered, as it was last greyed: what a choice is judged by is what shows.
        private bool[] m_Offered;

        // The entry a party member is being chosen for; -1 for none.
        private int m_ChoosingFor;

        // Whether a choice of party members the menu opened itself is open, and whether it is of everyone shown at once.
        private bool m_ChoosingOwn;
        private bool m_ChoosingAll;

        // Whether a notice is shown, and what follows once it closes; null for nothing.
        private bool   m_ShowingNotice;
        private Action m_NoticeClosed;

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
            m_ChoosingOwn   = false;
            m_ChoosingAll   = false;
            m_ShowingNotice = false;
            m_NoticeClosed  = null;

            m_MenuUI.OnCursorMoved     += OnCursorMoved;
            m_MenuUI.OnEntriesFound    += GreyEntries;
            m_MenuUI.OnEntryChosen     += OnEntryChosen;
            m_MenuUI.OnMemberChosen    += OnMemberChosen;
            m_MenuUI.OnNoticeConfirmed += OnNoticeConfirmed;
            m_MenuUI.OnNoticeTimedOut  += CloseNotice;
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

        bool ICursorMenu.TryFindStep(ulong name, out NavigationMoveEvent.Direction direction)
        {
            return m_MenuUI.TryFindStep(name, out direction);
        }

        protected void SetInputEnabled(bool enabled)
        {
            m_MenuUI.SetInputEnabled(enabled);
        }

        // Under a notice, Cancel closes it, and while a member is chosen it ends the choice; nothing else is the menu's.
        bool IInputContext.Handle(ulong action)
        {
            if (m_ShowingNotice)
            {
                if (action == CoreActions.Cancel)
                {
                    PlaySound(m_SystemSounds.Cancel);
                    CloseNotice();
                }

                return true;
            }

            if (!ChoosingMembers)
            {
                return HandleAction(action);
            }

            if (action == CoreActions.Cancel)
            {
                PlaySound(m_SystemSounds.Cancel);

                if (!PutBackMember())
                {
                    EndMemberChoice();
                }
            }

            return true;
        }

        bool IInputContext.TakesMovement => true;

        /// <summary>Whether a choice of party members is open, an entry's or the menu's own.</summary>
        protected bool ChoosingMembers => m_ChoosingFor >= 0 || m_ChoosingOwn;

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
                                     (entry.Command == 0 || CanCarryOut(entry.Command)) &&
                                     MenuEntryConditions.Holds(entry.When, m_VariableMap, m_MemoryService);

                m_Offered[i] = offered;
                m_MenuUI.SetEntryGreyed(i, !offered);
            }
        }

        // An entry clicked while members are chosen is not the menu's, as a press would not be.
        private void OnEntryChosen(int entry)
        {
            if (ChoosingMembers)
            {
                return;
            }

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
                m_MenuUI.ChooseMembers(false, -1);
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
            if (m_ChoosingOwn)
            {
                OnMembersChosen(m_ChoosingAll ? m_MenuUI.GetShownRecords() : new[] { record });
                return;
            }

            if (m_ChoosingFor < 0)
            {
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_ChosenMember.Set(record);
            m_MenuModule.PushMenu(m_MenuUI.Entries[m_ChoosingFor].Opens).FireAndForget();
        }

        /// <summary>
        /// Opens a choice of the layout's party members who show someone, from the element the cursor is on: one of them,
        /// the cursor starting on the member showing <paramref name="startRecord" /> or else the first, or with
        /// <paramref name="all" /> all of them at once. The choice is the menu's to answer, in
        /// <see cref="OnMembersChosen" />, and to end; Cancel ends it, back on that element. At least one member must
        /// show someone (<see cref="IMenuUI.ShowsAMember" />).
        /// </summary>
        protected void ChooseMembers(bool all, int startRecord)
        {
            m_ChoosingOwn = true;
            m_ChoosingAll = all;
            m_MenuUI.ChooseMembers(all, startRecord);
        }

        /// <summary>
        /// The player chose in a choice the menu opened (<see cref="ChooseMembers" />): the roster record of the member, or
        /// of every member shown. The choice stays open until the menu ends it.
        /// </summary>
        protected virtual void OnMembersChosen(int[] records)
        {
        }

        /// <summary>
        /// As <see cref="ChooseMembers" /> for one member, of those showing the party's own slots alone. At least one slot
        /// must show someone.
        /// </summary>
        private protected void ChooseFromParty()
        {
            m_ChoosingOwn = true;
            m_ChoosingAll = false;
            m_MenuUI.ChooseFromParty();
        }

        /// <summary>Puts back a member picked in a choice that goes on, as Cancel does before it ends one; false with none picked.</summary>
        private protected virtual bool PutBackMember() => false;

        /// <summary>Ends any choice of party members, the cursor back on the element it was opened from.</summary>
        protected void EndMemberChoice()
        {
            if (!ChoosingMembers)
            {
                return;
            }

            m_ChoosingFor = -1;
            m_ChoosingOwn = false;
            m_ChoosingAll = false;
            m_MenuUI.EndMemberChoice();
        }

        /// <summary>
        /// Shows a text in the layout's <see cref="UI.MenuNotice" /> and waits: Confirm, Cancel or a click closes it with its
        /// own sound, or the time its layout gives it runs out, in silence. The menu takes nothing else until then, and the
        /// cursor goes back to the element it was on, so what is behind the notice is brought up to date before it.
        /// </summary>
        /// <param name="text">
        /// The hash of the text's key, in a sheet the menu has loaded; 0 for none, which shows nothing and goes straight on.
        /// </param>
        /// <param name="record">
        /// The roster record of the member it is about, one the layout shows, for <c>{Name}</c>; -1 for no one.
        /// </param>
        /// <param name="firstAmount">The number <c>{Amount}</c> shows.</param>
        /// <param name="secondAmount">The number <c>{Amount 2}</c> shows.</param>
        /// <param name="closed">What follows once it has closed, another notice among it; null for nothing.</param>
        protected void ShowNotice(ulong text, int record, long firstAmount, long secondAmount, Action closed)
        {
            if (text == 0)
            {
                closed?.Invoke();
                return;
            }

            m_ShowingNotice = true;
            m_NoticeClosed  = closed;
            m_MenuUI.ShowNotice(text, record, firstAmount, secondAmount);
        }

        private void OnNoticeConfirmed()
        {
            PlaySound(m_SystemSounds.Confirm);
            CloseNotice();
        }

        private void CloseNotice()
        {
            Action closed = m_NoticeClosed;

            m_ShowingNotice = false;
            m_NoticeClosed  = null;
            m_MenuUI.HideNotice();

            closed?.Invoke();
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
        /// Whether an entry naming <paramref name="command" />, the hash of the command's name, is offered now, besides any
        /// variable it names: the menu's own conditions, such as name entry's Type needing a keyboard. Asked as the menu
        /// opens and as it resumes.
        /// </summary>
        protected virtual bool CanCarryOut(ulong command)
        {
            return true;
        }

        /// <summary>
        /// An offered entry naming a command was chosen: work the menu carries out itself, playing its own sound, as the
        /// title's New Game and Quit. Never written by hand: Menu's source generator writes it for a <c>partial</c> menu
        /// from the <see cref="MenuCommandAttribute" /> methods of its interfaces, calling the one named.
        /// </summary>
        /// <param name="command">The hash of the command's name.</param>
        /// <param name="entry">
        /// The entry's place among the UI's entries, which tells apart two naming one command, as the Item menu's lists by
        /// kind do; handed to a command taking an <c>int</c>.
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

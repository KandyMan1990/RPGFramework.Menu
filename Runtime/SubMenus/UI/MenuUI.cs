using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.UI;
using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    public abstract class MenuUI<TMenuUI> : IMenuUI where TMenuUI : IMenuUI
    {
        event Action IMenuUI.OnBackButtonPressed
        {
            add => m_OnBackButtonPressed += value;
            remove => m_OnBackButtonPressed -= value;
        }

        event Action IMenuUI.OnCursorMoved
        {
            add => m_OnCursorMoved += value;
            remove => m_OnCursorMoved -= value;
        }

        event Action IMenuUI.OnEntriesFound
        {
            add => m_OnEntriesFound += value;
            remove => m_OnEntriesFound -= value;
        }

        event Action<int> IMenuUI.OnEntryChosen
        {
            add => m_OnEntryChosen += value;
            remove => m_OnEntryChosen -= value;
        }

        event Action<int> IMenuUI.OnMemberChosen
        {
            add => m_OnMemberChosen += value;
            remove => m_OnMemberChosen -= value;
        }

        event Action IMenuUI.OnNoticeConfirmed
        {
            add => m_OnNoticeConfirmed += value;
            remove => m_OnNoticeConfirmed -= value;
        }

        event Action IMenuUI.OnNoticeTimedOut
        {
            add => m_OnNoticeTimedOut += value;
            remove => m_OnNoticeTimedOut -= value;
        }

        IReadOnlyList<MenuChoice> IMenuUI.Entries => m_Choices;

        VisualElement IMenuUI.GetDefaultFocusedElement() => GetDefaultFocusedElement();
        VisualElement IMenuUI.GetLastFocusedElement()    => m_LastFocusedElement;

        private const string GREYED_CLASS    = "rpg-greyed";
        private const string HELP_LINE_CLASS = "rpg-help-line";
        private const string TARGETED_CLASS  = "rpg-targeted";

        private event Action      m_OnBackButtonPressed;
        private event Action      m_OnCursorMoved;
        private event Action      m_OnEntriesFound;
        private event Action<int> m_OnEntryChosen;
        private event Action<int> m_OnMemberChosen;
        private event Action      m_OnNoticeConfirmed;
        private event Action      m_OnNoticeTimedOut;

        protected readonly IMenuUIProvider      m_UIProvider;
        protected readonly ILocalisationService m_LocalisationService;

        /// <summary>Reads the layout's marked-up labels as the menu's text is shown; one the UI adds afterwards needs it again.</summary>
        protected readonly IMarkupService m_MarkupService;

        protected VisualElement m_UIInstance;

        protected VisualElement m_LastFocusedElement;

        /// <summary>The scope the UI's elements are linked in, for the cursor to move between them and be chosen.</summary>
        protected SelectionScope m_Selection;

        /// <summary>The layout's party members, in its order, found as its entries are.</summary>
        protected PartyMember[] m_Members;

        private ulong[]      m_Sheets;
        private MenuEntry[]  m_Entries;
        private MenuChoice[] m_Choices;
        private MarkupLabel  m_HelpLine;
        private MenuNotice   m_Notice;

        // The element a choice of party member was opened from, which the cursor goes back to; null for none.
        private VisualElement m_ChoosingFrom;

        // The element the cursor was on as a notice took it, which it goes back to; null for none.
        private VisualElement m_NoticeFrom;

        private bool m_TakesInput;

        /// <summary>The element a choice of party members was opened from, while one is open; null otherwise.</summary>
        protected VisualElement ChoosingFrom => m_ChoosingFrom;

        /// <summary>Whether the menu takes input: not while it fades, nor during a change of menu or module.</summary>
        protected bool TakesInput => m_TakesInput;

        protected MenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService, IMarkupService markupService)
        {
            m_UIProvider          = uiProvider;
            m_LocalisationService = localisationService;
            m_MarkupService       = markupService;
            m_Selection           = null;
            m_Members             = Array.Empty<PartyMember>();
            m_Sheets              = Array.Empty<ulong>();
            m_Entries             = Array.Empty<MenuEntry>();
            m_Choices             = Array.Empty<MenuChoice>();
            m_HelpLine            = null;
            m_Notice              = null;
            m_ChoosingFrom        = null;
            m_NoticeFrom          = null;
            m_TakesInput          = false;
        }

        async Task IMenuUI.OnEnterAsync(VisualElement parent, ulong menuId, Dictionary<string, object> args)
        {
            VisualTreeAsset uiAsset = m_UIProvider.GetLayout(menuId);
            uiAsset.CloneTree(parent);

            m_UIInstance = parent[parent.childCount - 1];
            m_Selection  = new SelectionScope(m_UIInstance);

            m_Selection.Moved += OnSelectionMoved;

            AddEntries();
            FindEntries();

            ShowUI(false);

            m_Sheets = WithHelpSheets(GetSheets());

            await m_LocalisationService.LoadNewLocalisationDataAsync(m_Sheets);

            await OnEnterAsync(args);

            HookupUI();

            m_OnEntriesFound?.Invoke();

            Localise();

            ShowUI(true);

            GetDefaultFocusedElement()?.Focus();

            OnEnterComplete();

            await OnShowAnimationAsync();
        }

        async Task IMenuUI.OnSuspendAsync(bool hideUI)
        {
            m_LastFocusedElement = (VisualElement)m_UIInstance.focusController.focusedElement;

            await OnHideAnimationAsync();

            ShowUI(!hideUI);

            m_LocalisationService.UnloadLocalisationData(m_Sheets);

            await OnSuspendAsync(hideUI);
        }

        async Task IMenuUI.OnResumeAsync()
        {
            await m_LocalisationService.LoadNewLocalisationDataAsync(m_Sheets);

            Localise();

            ShowUI(true);

            await OnResumeAsync();

            m_LastFocusedElement?.Focus();
            m_LastFocusedElement = null;

            await OnShowAnimationAsync();
        }

        async Task IMenuUI.OnExitAsync()
        {
            SetInputEnabled(false);

            await OnHideAnimationAsync();

            await OnExitAsync();

            m_UIInstance.RemoveFromHierarchy();
            m_UIInstance   = null;
            m_Selection    = null;
            m_Members      = Array.Empty<PartyMember>();
            m_Entries      = Array.Empty<MenuEntry>();
            m_Choices      = Array.Empty<MenuChoice>();
            m_HelpLine     = null;
            m_Notice       = null;
            m_ChoosingFrom = null;
            m_NoticeFrom   = null;
        }

        void IMenuUI.SetInputEnabled(bool enabled)
        {
            SetInputEnabled(enabled);
        }

        bool IMenuUI.TryFindStep(ulong name, out NavigationMoveEvent.Direction direction)
        {
            return m_Selection.TryFindStep(name, out direction);
        }

        void IMenuUI.SetEntryGreyed(int entry, bool greyed)
        {
            m_Entries[entry].EnableInClassList(GREYED_CLASS, greyed);
        }

        bool IMenuUI.ShowsAMember
        {
            get
            {
                for (int i = 0; i < m_Members.Length; i++)
                {
                    if (m_Members[i].Record >= 0)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        // Only the members showing someone take the cursor, as an empty slot is hidden. Choosing them all, only the first
        // takes it, linked to nothing, so a press moves nothing and plays nothing.
        void IMenuUI.ChooseMembers(bool all, int startRecord)
        {
            ChooseAmong(ShownMembers(false), all, startRecord);
        }

        void IMenuUI.ChooseFromParty()
        {
            ChooseAmong(ShownMembers(true), false, -1);
        }

        private void ChooseAmong(PartyMember[] shown, bool all, int startRecord)
        {
            PartyMember start = shown[0];

            m_ChoosingFrom = m_UIInstance.focusController.focusedElement as VisualElement;

            for (int i = 0; i < shown.Length; i++)
            {
                if (all)
                {
                    shown[i].AddToClassList(TARGETED_CLASS);
                }
                else
                {
                    shown[i].focusable = true;

                    if (shown[i].Record == startRecord)
                    {
                        start = shown[i];
                    }
                }
            }

            if (all)
            {
                start.focusable = true;
                m_Selection.SetNeighbour(start, NavigationMoveEvent.Direction.Up, null);
                m_Selection.SetNeighbour(start, NavigationMoveEvent.Direction.Down, null);
            }
            else
            {
                m_Selection.LinkColumn(shown, true);
            }

            start.Focus();
        }

        int[] IMenuUI.GetShownRecords()
        {
            PartyMember[] shown   = ShownMembers(false);
            int[]         records = new int[shown.Length];

            for (int i = 0; i < shown.Length; i++)
            {
                records[i] = shown[i].Record;
            }

            return records;
        }

        // Suspended under the menu a member was chosen for, the UI focuses the element the choice was opened from as it
        // shows again.
        void IMenuUI.EndMemberChoice()
        {
            VisualElement from = m_ChoosingFrom;

            m_ChoosingFrom = null;

            if (m_LastFocusedElement != null)
            {
                m_LastFocusedElement = from;
            }
            else
            {
                from?.Focus();
            }

            for (int i = 0; i < m_Members.Length; i++)
            {
                m_Members[i].focusable = false;
                m_Members[i].RemoveFromClassList(TARGETED_CLASS);
            }
        }

        void IMenuUI.ShowNotice(ulong text, int record, long firstAmount, long secondAmount)
        {
            m_NoticeFrom = m_UIInstance.focusController.focusedElement as VisualElement;

            m_Notice.Show(m_LocalisationService.Get(text), NameOf(record), firstAmount, secondAmount);
        }

        void IMenuUI.HideNotice()
        {
            VisualElement from = m_NoticeFrom;

            m_NoticeFrom = null;

            from?.Focus();
            m_Notice.Hide();
        }

        // As the layout shows the member's name, the one the player chose among them; null for no one.
        private string NameOf(int record)
        {
            for (int i = 0; i < m_Members.Length; i++)
            {
                if (record >= 0 && m_Members[i].Record == record)
                {
                    return m_Members[i].Q<PartyMemberName>()?.text;
                }
            }

            return null;
        }

        private static bool ShowsSomeone(PartyMember member, bool partyOnly)
        {
            return member.Record >= 0 && (!partyOnly || member.ShowsSlot);
        }

        private PartyMember[] ShownMembers(bool partyOnly)
        {
            int count = 0;

            for (int i = 0; i < m_Members.Length; i++)
            {
                if (ShowsSomeone(m_Members[i], partyOnly))
                {
                    count++;
                }
            }

            PartyMember[] shown = new PartyMember[count];
            int           place = 0;

            for (int i = 0; i < m_Members.Length; i++)
            {
                if (ShowsSomeone(m_Members[i], partyOnly))
                {
                    shown[place++] = m_Members[i];
                }
            }

            return shown;
        }

        private void SetInputEnabled(bool enabled)
        {
            m_TakesInput = enabled;

            m_Selection.SetInputEnabled(enabled);

            if (enabled)
            {
                OnInputEnabled();
            }
        }

        /// <summary>The menu has begun taking input: once its screen is revealed, and again whenever it had stopped.</summary>
        private protected virtual void OnInputEnabled()
        {
        }

        protected virtual Task OnEnterAsync(Dictionary<string, object> args)
        {
            return Task.CompletedTask;
        }

        protected virtual void OnEnterComplete()
        {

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
            m_LocalisationService.UnloadLocalisationData(m_Sheets);

            return Task.CompletedTask;
        }

        protected virtual void HookupUI()
        {
        }

        /// <summary>
        /// What the UI changes in its layout in code before the layout's entries are found or any of it is styled: entries it
        /// makes, as the title adds the debug room's, or those it takes out.
        /// </summary>
        protected virtual void AddEntries()
        {
        }

        /// <summary>
        /// The element the cursor starts on as the menu opens: by default the entry marked to, while it is offered, else
        /// the layout's first entry, or none without one.
        /// </summary>
        protected virtual VisualElement GetDefaultFocusedElement()
        {
            for (int i = 0; i < m_Entries.Length; i++)
            {
                if (m_Entries[i].DefaultFocus && !m_Entries[i].ClassListContains(GREYED_CLASS))
                {
                    return m_Entries[i];
                }
            }

            return m_Entries.Length > 0 ? m_Entries[0] : null;
        }

        /// <summary>
        /// The sheets the menu loads while it is on top, by their names' hashes: those its layout's localised texts name.
        /// </summary>
        protected virtual ulong[] GetSheets() => new LocalisedTexts(m_UIInstance).Sheets;

        /// <summary>The sheets in either list, each once.</summary>
        private protected static ulong[] JoinSheets(ulong[] first, ulong[] second)
        {
            ulong[] sheets = new ulong[first.Length + second.Length];
            int     count  = first.Length;

            Array.Copy(first, sheets, count);

            for (int i = 0; i < second.Length; i++)
            {
                if (Array.IndexOf(sheets, second[i], 0, count) < 0)
                {
                    sheets[count++] = second[i];
                }
            }

            Array.Resize(ref sheets, count);

            return sheets;
        }

        /// <summary>The hash of the name of the sheet a key, <c>Sheet/Key</c>, is in.</summary>
        private protected static ulong SheetOf(string key) => Fnv1a64.Hash(key.AsSpan(0, key.IndexOf('/')));

        /// <summary>The elements of a row's layout that are each a <typeparamref name="T" />, in its order.</summary>
        private protected static T[] FindElements<T>(VisualElement layout) where T : class
        {
            List<VisualElement> descendants = layout.Query<VisualElement>().ToList();
            int                 count       = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                if ((descendants[i] as T) != null)
                {
                    count++;
                }
            }

            T[] elements = new T[count];
            int next     = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                T element = descendants[i] as T;

                if (element != null)
                {
                    elements[next++] = element;
                }
            }

            return elements;
        }

        /// <summary>
        /// Shows the menu's text in the current language: what the code chooses (<see cref="LocaliseUI" />), then every
        /// localised text in its layout, found afresh, as a menu may have added or removed some, each marked-up label
        /// reading its own.
        /// </summary>
        protected void Localise()
        {
            LocaliseUI();
            NameMembers();

            m_MarkupService.Attach(m_UIInstance);

            new LocalisedTexts(m_UIInstance).Show(m_LocalisationService);

            ShowHelp();
        }

        /// <summary>Shows the focused element's help again, for what it says having changed while it kept the cursor.</summary>
        private protected void ShowHelp()
        {
            ShowHelp(m_UIInstance.focusController?.focusedElement as VisualElement);
        }

        /// <summary>Text the code chooses: which of the layout's texts shows, or the entry one shows by hash.</summary>
        protected virtual void LocaliseUI()
        {
        }

        /// <summary>
        /// The help line's text while the cursor is on <paramref name="focused" />, which is not an entry, such as a row the
        /// UI made, in the current language, with the numbers it describes where it describes an effect: empty by default.
        /// </summary>
        protected virtual MenuHelp GetHelp(VisualElement focused)
        {
            return string.Empty;
        }

        protected virtual void ShowUI(bool isShow)
        {
            m_UIInstance.SetEnabledAndVisible(isShow);
        }

        protected void RaiseOnBackButtonPressed()
        {
            m_OnBackButtonPressed?.Invoke();
        }

        /// <summary>For a cursor the UI moves itself, outside the scope its elements are linked in.</summary>
        private protected void RaiseOnCursorMoved()
        {
            m_OnCursorMoved?.Invoke();
        }

        private void OnSelectionMoved()
        {
            m_OnCursorMoved?.Invoke();
        }

        // The layout's entries in its order, a wrapping column unless the UI links them otherwise as it is hooked up.
        private void FindEntries()
        {
            m_Entries = m_UIInstance.Query<MenuEntry>().ToList().ToArray();
            m_Choices = new MenuChoice[m_Entries.Length];

            for (int i = 0; i < m_Entries.Length; i++)
            {
                int entry = i;

                m_Choices[i] = m_Entries[i].ToChoice();
                m_Selection.RegisterChosen(m_Entries[i], () => m_OnEntryChosen?.Invoke(entry));
                m_Selection.SetName(m_Entries[i], m_Entries[i].ToCursorName());
            }

            m_Selection.LinkColumn(m_Entries, true);

            FindMembers();
            FindNotice();

            m_HelpLine = m_UIInstance.Q<MarkupLabel>(className: HELP_LINE_CLASS);

            if (m_HelpLine != null)
            {
                m_UIInstance.RegisterCallback<FocusInEvent>(OnFocusIn);
            }
        }

        // Each member is in the scope from the start, as it keeps what it holds, but takes the cursor only while a choice of
        // member is open.
        private void FindMembers()
        {
            m_Members = m_UIInstance.Query<PartyMember>().ToList().ToArray();

            for (int i = 0; i < m_Members.Length; i++)
            {
                PartyMember member = m_Members[i];

                m_Selection.RegisterChosen(member, () => m_OnMemberChosen?.Invoke(member.Record));
                member.RegisterCallback<FocusInEvent>(ScrollToMember);

                member.focusable = false;
            }
        }

        private void FindNotice()
        {
            m_Notice = m_UIInstance.Q<MenuNotice>();

            if (m_Notice == null)
            {
                return;
            }

            m_Notice.Confirmed += () => m_OnNoticeConfirmed?.Invoke();
            m_Notice.TimedOut  += () => m_OnNoticeTimedOut?.Invoke();

            m_Notice.Hide();
        }

        // Named by whom each shows, as they were last shown.
        private void NameMembers()
        {
            for (int i = 0; i < m_Members.Length; i++)
            {
                m_Selection.SetName(m_Members[i], m_Members[i].Character);
            }
        }

        // A member taking the cursor in a column longer than the screen is scrolled to.
        private static void ScrollToMember(FocusInEvent evt)
        {
            VisualElement member = (VisualElement)evt.currentTarget;

            member.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(member);
        }

        // The sheets the entries' help is in, beside the layout's own.
        private ulong[] WithHelpSheets(ulong[] sheets)
        {
            ulong[] found = new ulong[sheets.Length + m_Entries.Length];
            int     count = sheets.Length;

            Array.Copy(sheets, found, count);

            for (int i = 0; i < m_Entries.Length; i++)
            {
                string help = m_Entries[i].Help;

                if (string.IsNullOrEmpty(help))
                {
                    continue;
                }

                ulong sheet = SheetOf(help);

                if (Array.IndexOf(found, sheet, 0, count) < 0)
                {
                    found[count++] = sheet;
                }
            }

            ulong[] withHelp = new ulong[count];
            Array.Copy(found, withHelp, count);

            return withHelp;
        }

        private void OnFocusIn(FocusInEvent evt)
        {
            ShowHelp(evt.target as VisualElement);
        }

        private void ShowHelp(VisualElement focused)
        {
            if (m_HelpLine == null)
            {
                return;
            }

            // Under a notice the help is still that of the element the cursor was on, and while a member is chosen that of
            // the element the choice was opened from.
            if (m_ChoosingFrom != null)
            {
                focused = m_ChoosingFrom;
            }
            else if (m_NoticeFrom != null)
            {
                focused = m_NoticeFrom;
            }

            int      entry = Array.IndexOf(m_Entries, focused);
            MenuHelp help  = entry < 0 ? GetHelp(focused) : EntryHelp(m_Entries[entry].Help);

            help.ShowOn(m_HelpLine);
        }

        private MenuHelp EntryHelp(string key)
        {
            return string.IsNullOrEmpty(key) ? string.Empty : m_LocalisationService.Get(key);
        }

        protected virtual async Task OnShowAnimationAsync()
        {
            await Awaitable.NextFrameAsync();
        }

        protected virtual async Task OnHideAnimationAsync()
        {
            await Awaitable.NextFrameAsync();
        }
    }
}

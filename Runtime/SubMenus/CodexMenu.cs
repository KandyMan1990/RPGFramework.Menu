using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.Menu.Tutorials;
using Unity.Mathematics;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace RPGFramework.Menu.SubMenus
{
    internal sealed partial class CodexMenu : Menu<ICodexMenuUI>, ICodexMenu
    {
        private const int NO_ROW = -1;

        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly ICodexDatabaseLoader    m_CodexLoader;
        private readonly ITutorialDatabaseLoader m_TutorialLoader;
        private readonly ICodexStateStore        m_States;
        private readonly IMenuArgsStore          m_ArgsStore;

        // The links followed to the page being read.
        private readonly CodexTrail m_Trail;

        private ICodexDatabase    m_Codex;
        private ITutorialDatabase m_Tutorials;
        private CodexList         m_List;

        // The listed category's entries in order, each one's state and whether it is known; the first of each in use.
        private CodexEntryDefinition[] m_Entries;
        private byte[]                 m_EntryStates;
        private bool[]                 m_Known;
        private CodexRow[]             m_Rows;

        // Whether each row's entry is unread, and any of the category each of the UI's entries lists.
        private bool[] m_UnreadRows;
        private bool[] m_UnreadCategories;

        // The entry whose category is listed, by its place among the UI's entries; -1 for none.
        private int m_Listing;

        // The entry read, or read last, and its row, NO_ROW while it is shown on its own.
        private CodexEntryDefinition m_Reading;
        private int                  m_ReadingRow;

        // The name of the entry or the category it was opened on; 0 for neither.
        private ulong m_OpenedOn;

        public CodexMenu(ICodexMenuUI            codexMenuUI,
                         IInputRouter            inputRouter,
                         IMenuModule             menuModule,
                         ISfxPlayer              sfxPlayer,
                         ISystemSoundConfig      systemSounds,
                         IVariableMap            variableMap,
                         IMemoryService          memoryService,
                         IChosenMemberStore      chosenMember,
                         ICodexDatabaseLoader    codexLoader,
                         ITutorialDatabaseLoader tutorialLoader,
                         ICodexStateStore        states,
                         IMenuArgsStore          argsStore) : base(codexMenuUI,
                                                                   inputRouter,
                                                                   menuModule,
                                                                   sfxPlayer,
                                                                   systemSounds,
                                                                   variableMap,
                                                                   memoryService,
                                                                   chosenMember)
        {
            m_CodexLoader      = codexLoader;
            m_TutorialLoader   = tutorialLoader;
            m_States           = states;
            m_ArgsStore        = argsStore;
            m_Trail            = new CodexTrail();
            m_Codex            = null;
            m_Tutorials        = null;
            m_List             = null;
            m_Entries          = Array.Empty<CodexEntryDefinition>();
            m_EntryStates      = Array.Empty<byte>();
            m_Known            = Array.Empty<bool>();
            m_Rows             = Array.Empty<CodexRow>();
            m_UnreadRows       = Array.Empty<bool>();
            m_UnreadCategories = Array.Empty<bool>();
            m_Listing          = -1;
            m_Reading          = null;
            m_ReadingRow       = NO_ROW;
            m_OpenedOn         = 0;

            m_MenuUI.OnEntriesFound   += OnEntriesFound;
            m_MenuUI.OnShown          += OnShown;
            m_MenuUI.OnRowChosen      += OnRowChosen;
            m_MenuUI.OnPageTurned     += OnPageTurned;
            m_MenuUI.OnLinkFollowed   += OnLinkFollowed;
            m_MenuUI.OnTutorialChosen += OnTutorialChosen;
            m_MenuUI.OnPageFinished   += OnPageFinished;
        }

        // Before the UI enters, which loads the sheets the codex names with its layout's and makes a row for each entry of
        // the longest category.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
            m_Codex     = await m_CodexLoader.LoadAsync();
            m_Tutorials = await m_TutorialLoader.LoadAsync();

            TakeArgument();

            int longest = Longest(m_Codex.Entries);

            m_List        = new CodexList(longest);
            m_Entries     = new CodexEntryDefinition[longest];
            m_EntryStates = new byte[longest];
            m_Known       = new bool[longest];
            m_Rows        = new CodexRow[longest];
            m_UnreadRows  = new bool[longest];

            m_MenuUI.SetCodex(m_Codex, longest);

            await base.OnEnterAsync(args);
        }

        // After the UI has gone, as its rows show the codex's pictures.
        protected override Task OnExitAsync()
        {
            m_Codex.Dispose();
            m_Codex     = null;
            m_Tutorials = null;
            m_Reading   = null;

            return base.OnExitAsync();
        }

        // Reading, back from the page; on the list, to its category's entry; on the entries, the menu closes.
        protected override bool HandleAction(ulong action)
        {
            if (action != CoreActions.Cancel)
            {
                return true;
            }

            PlaySound(m_SystemSounds.Cancel);

            if (m_MenuUI.Reading)
            {
                GoBack();
            }
            else if (m_MenuUI.FocusedRow >= 0)
            {
                m_MenuUI.FocusEntry(m_Listing);
            }
            else
            {
                m_MenuModule.PopMenu().FireAndForget();
            }

            return true;
        }

        // To the page the last link was followed from; at the first, to the row read, or out of the menu where it was opened
        // on the entry.
        private void GoBack()
        {
            if (m_Trail.TryGoBack(out CodexStep step))
            {
                Open(step.Entry, step.Place, step.Alone);
            }
            else if (m_ReadingRow == NO_ROW)
            {
                m_MenuModule.PopMenu().FireAndForget();
            }
            else
            {
                m_MenuUI.FocusRow(m_ReadingRow);
            }
        }

        // A category with no row to show is refused, the cursor staying on its entry.
        void ICodexMenu.List(int entry)
        {
            List(entry);
            ShowList(0);

            if (m_List.Count == 0)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_MenuUI.FocusRow(0);
        }

        // Another menu's argument is left alone, and the codex's own forgotten once read, as an entry of a menu opens the
        // codex without setting it. The entry it names is known before anything is listed.
        private void TakeArgument()
        {
            MenuArgs args = m_ArgsStore.Args;

            if (args.MenuId != MenuIds.Codex)
            {
                return;
            }

            m_ArgsStore.Set(new MenuArgs(MenuIds.Codex));

            m_OpenedOn = args.Argument;

            CodexEntryDefinition entry = Find(m_OpenedOn);

            if (entry != null)
            {
                m_States.Raise(entry, entry.ListedFrom);
            }
        }

        // An entry is read on its own, or its category listed where the layout has no page to read. A category is listed,
        // the cursor on its entry; one the layout does not list leaves the codex as its name alone opens it.
        private void OpenAt(ulong name)
        {
            CodexEntryDefinition entry = Find(name);

            if (entry != null && m_MenuUI.CanRead)
            {
                ReadAlone(entry, default);
                return;
            }

            int listing = ListingOf(entry == null ? name : entry.Category);

            if (listing < 0)
            {
#if UNITY_EDITOR
                Debug.LogError($"{nameof(CodexMenu)}: opened on {name}, which is no entry of the codex and no category its layout has an entry for");
#endif
                return;
            }

            List(listing);
            ShowList(0);

            m_MenuUI.FocusEntry(listing);
        }

        // It opens on the first entry's category, the cursor on the entries.
        private void OnEntriesFound()
        {
            m_UnreadCategories = new bool[m_MenuUI.Entries.Count];

            List(0);
            ShowList(0);
        }

        // Before a frame of the list is drawn.
        private void OnShown()
        {
            if (m_OpenedOn != 0)
            {
                OpenAt(m_OpenedOn);
            }
        }

        // A locked row is refused, as is any where the layout has no page to read.
        private void OnRowChosen(int row)
        {
            if (m_List.IsLocked(row) || !m_MenuUI.CanRead)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Trail.Clear();

            Read(row, default);
        }

        // To the next known entry either way, wrapping; with only the one known, or one shown on its own, the page stays.
        private void OnPageTurned(int by)
        {
            int row = m_ReadingRow == NO_ROW ? NO_ROW : m_List.Turn(m_ReadingRow, by);

            if (row == m_ReadingRow)
            {
                return;
            }

            PlaySound(m_SystemSounds.Cursor);

            Read(row, default);
        }

        // A link shows only while the entry it leads to is known, so there is always one to read.
        private void OnLinkFollowed(ulong entry)
        {
            PlaySound(m_SystemSounds.Confirm);

            m_Trail.Follow(new CodexStep(m_Reading.Entry, m_MenuUI.Place, m_ReadingRow == NO_ROW));

            Open(entry, default, false);
        }

        private void OnTutorialChosen(ulong tutorial)
        {
            PlaySound(m_SystemSounds.Confirm);

            m_ArgsStore.Set(new MenuArgs(MenuIds.Tutorial, tutorial));
            m_MenuModule.PushMenu(MenuIds.Tutorial).FireAndForget();
        }

        private void OnPageFinished()
        {
            PlaySound(m_SystemSounds.Confirm);

            GoBack();
        }

        // Its category is listed with it, unless it is shown on its own: as it was left, or where the layout has no entry
        // for the category.
        private void Open(ulong name, CodexPlace place, bool alone)
        {
            CodexEntryDefinition entry   = Find(name);
            int                  listing = alone ? -1 : ListingOf(entry.Category);

            if (listing < 0)
            {
                ReadAlone(entry, place);
                return;
            }

            if (listing != m_Listing)
            {
                List(listing);
                ShowList(RowOf(entry));
            }

            Read(RowOf(entry), place);
        }

        private void Read(int row, CodexPlace place)
        {
            m_Reading    = m_Rows[row].Entry;
            m_ReadingRow = row;

            m_MenuUI.Read(row, place);

            MarkRead(m_Reading);
        }

        private void ReadAlone(CodexEntryDefinition entry, CodexPlace place)
        {
            m_Reading    = entry;
            m_ReadingRow = NO_ROW;

            m_MenuUI.ReadAlone(Row(entry, m_States.Read(entry), NumberOf(entry), false), place);

            MarkRead(entry);
        }

        // Shown on its own, it may be a row of the category listed all the same.
        private void MarkRead(CodexEntryDefinition entry)
        {
            m_States.MarkRead(entry);

            ShowUnread();
        }

        // A layout with no page to read marks nothing, as nothing in it would clear a mark.
        private void ShowUnread()
        {
            bool canRead = m_MenuUI.CanRead;

            for (int row = 0; row < m_UnreadRows.Length; row++)
            {
                m_UnreadRows[row] = canRead && row < m_List.Count && m_States.IsUnread(m_Rows[row].Entry);
            }

            for (int i = 0; i < m_UnreadCategories.Length; i++)
            {
                m_UnreadCategories[i] = canRead && HasUnread(m_MenuUI.GetCategory(i));
            }

            m_MenuUI.ShowUnread(m_UnreadRows, m_UnreadCategories);
        }

        private bool HasUnread(ulong category)
        {
            IReadOnlyList<CodexEntryDefinition> entries = m_Codex.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Category == category && m_States.IsUnread(entries[i]))
                {
                    return true;
                }
            }

            return false;
        }

        // The UI's entry listing a category, the one listed now before any other; -1 for none.
        private int ListingOf(ulong category)
        {
            if (m_MenuUI.GetCategory(m_Listing) == category)
            {
                return m_Listing;
            }

            for (int i = 0; i < m_MenuUI.Entries.Count; i++)
            {
                if (m_MenuUI.GetCategory(i) == category)
                {
                    return i;
                }
            }

            return -1;
        }

        private int RowOf(CodexEntryDefinition entry)
        {
            int row = 0;

            while (m_Rows[row].Entry != entry)
            {
                row++;
            }

            return row;
        }

        // Its place in its category, counting from 1, as its row would show.
        private int NumberOf(CodexEntryDefinition entry)
        {
            IReadOnlyList<CodexEntryDefinition> entries = m_Codex.Entries;
            int                                 number  = 1;

            for (int i = 0; entries[i] != entry; i++)
            {
                if (entries[i].Category == entry.Category)
                {
                    number++;
                }
            }

            return number;
        }

        // Null for a category's name; a link always has its entry, as the export refuses one without.
        private CodexEntryDefinition Find(ulong name)
        {
            IReadOnlyList<CodexEntryDefinition> entries = m_Codex.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Entry == name)
                {
                    return entries[i];
                }
            }

            return null;
        }

        private void ShowList(int row)
        {
            m_MenuUI.ShowRows(m_Listing, m_Rows, m_List.Count, m_List.Found, m_List.Total, row);

            ShowUnread();
        }

        // Makes a row of each entry an entry of the menu's lists, for ShowList to show.
        private void List(int entry)
        {
            ulong                               category = m_MenuUI.GetCategory(entry);
            IReadOnlyList<CodexEntryDefinition> entries  = m_Codex.Entries;
            int                                 total    = 0;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Category != category)
                {
                    continue;
                }

                byte state = m_States.Read(entries[i]);

                m_Entries[total]     = entries[i];
                m_EntryStates[total] = state;
                m_Known[total]       = entries[i].IsListed(state);
                total++;
            }

            m_List.List(m_Known, total, m_MenuUI.ShowsLocked(entry));

            for (int row = 0; row < m_List.Count; row++)
            {
                int place = m_List.PlaceAt(row);

                m_Rows[row] = Row(m_Entries[place], m_EntryStates[place], m_List.NumberAt(row), m_List.IsLocked(row));
            }

            m_Listing = entry;
        }

        private CodexRow Row(CodexEntryDefinition entry, byte state, int number, bool locked)
        {
            return locked
                       ? new CodexRow(entry, state, number, true, Array.Empty<CodexParagraph>(), 0)
                       : new CodexRow(entry, state, number, false, ShownParagraphs(entry, state), m_Tutorials.FindFor(entry.Entry));
        }

        private CodexParagraph[] ShownParagraphs(CodexEntryDefinition entry, byte state)
        {
            CodexParagraph[] shown = new CodexParagraph[entry.Paragraphs.Count];
            int              count = 0;

            for (int i = 0; i < shown.Length; i++)
            {
                if (IsShown(entry.Paragraphs[i], state))
                {
                    shown[count++] = entry.Paragraphs[i];
                }
            }

            Array.Resize(ref shown, count);

            return shown;
        }

        // A link waits for the entry it leads to, with nothing to set.
        private bool IsShown(CodexParagraph paragraph, byte state)
        {
            if (!paragraph.Shows(state) || !MenuEntryConditions.Holds(paragraph.ShownWhen, m_VariableMap, m_MemoryService))
            {
                return false;
            }

            if (paragraph.LeadsTo == 0)
            {
                return true;
            }

            CodexEntryDefinition entry = Find(paragraph.LeadsTo);

            return entry.IsListed(m_States.Read(entry));
        }

        // The most entries any one category has.
        private static int Longest(IReadOnlyList<CodexEntryDefinition> entries)
        {
            Dictionary<ulong, int> counts  = new Dictionary<ulong, int>();
            int                    longest = 0;

            for (int i = 0; i < entries.Count; i++)
            {
                ulong category = entries[i].Category;
                int   count    = counts.TryGetValue(category, out int counted) ? counted + 1 : 1;

                counts[category] = count;
                longest          = math.max(longest, count);
            }

            return longest;
        }
    }
}

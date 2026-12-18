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
using Unity.Mathematics;

namespace RPGFramework.Menu.SubMenus
{
    internal sealed partial class CodexMenu : Menu<ICodexMenuUI>, ICodexMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly ICodexDatabaseLoader m_CodexLoader;
        private readonly ICodexStateStore     m_States;

        private ICodexDatabase m_Codex;
        private CodexList      m_List;

        // The listed category's entries in order, each one's state and whether it is known; the first of each in use.
        private CodexEntryDefinition[] m_Entries;
        private byte[]                 m_EntryStates;
        private bool[]                 m_Known;
        private CodexRow[]             m_Rows;

        // The entry whose category is listed, by its place among the UI's entries; -1 for none.
        private int m_Listing;

        public CodexMenu(ICodexMenuUI         codexMenuUI,
                         IInputRouter         inputRouter,
                         IMenuModule          menuModule,
                         ISfxPlayer           sfxPlayer,
                         ISystemSoundConfig   systemSounds,
                         IVariableMap         variableMap,
                         IMemoryService       memoryService,
                         IChosenMemberStore   chosenMember,
                         ICodexDatabaseLoader codexLoader,
                         ICodexStateStore     states) : base(codexMenuUI,
                                                             inputRouter,
                                                             menuModule,
                                                             sfxPlayer,
                                                             systemSounds,
                                                             variableMap,
                                                             memoryService,
                                                             chosenMember)
        {
            m_CodexLoader = codexLoader;
            m_States      = states;
            m_Codex       = null;
            m_List        = null;
            m_Entries     = Array.Empty<CodexEntryDefinition>();
            m_EntryStates = Array.Empty<byte>();
            m_Known       = Array.Empty<bool>();
            m_Rows        = Array.Empty<CodexRow>();
            m_Listing     = -1;

            m_MenuUI.OnEntriesFound += OnEntriesFound;
            m_MenuUI.OnRowChosen    += OnRowChosen;
        }

        // Before the UI enters, which loads the sheets the codex names with its layout's and makes a row for each entry of
        // the longest category.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
            m_Codex = await m_CodexLoader.LoadAsync();

            int longest = Longest(m_Codex.Entries);

            m_List        = new CodexList(longest);
            m_Entries     = new CodexEntryDefinition[longest];
            m_EntryStates = new byte[longest];
            m_Known       = new bool[longest];
            m_Rows        = new CodexRow[longest];

            m_MenuUI.SetCodex(m_Codex, longest);

            await base.OnEnterAsync(args);
        }

        // After the UI has gone, as its rows show the codex's pictures.
        protected override Task OnExitAsync()
        {
            m_Codex.Dispose();
            m_Codex = null;

            return base.OnExitAsync();
        }

        // On the list, the cursor goes back to its category's entry; on the entries, the menu closes.
        protected override bool HandleAction(ulong action)
        {
            if (action != CoreActions.Cancel)
            {
                return true;
            }

            PlaySound(m_SystemSounds.Cancel);

            if (m_MenuUI.FocusedRow >= 0)
            {
                m_MenuUI.FocusEntry(m_Listing);
            }
            else
            {
                m_MenuModule.PopMenu().FireAndForget();
            }

            return true;
        }

        // A category with no row to show is refused, the cursor staying on its entry.
        void ICodexMenu.List(int entry)
        {
            ShowList(entry);

            if (m_List.Count == 0)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_MenuUI.FocusRow(0);
        }

        // It opens on the first entry's category, the cursor on the entries.
        private void OnEntriesFound()
        {
            ShowList(0);
        }

        private void OnRowChosen(int row)
        {
            if (m_List.IsLocked(row))
            {
                PlaySound(m_SystemSounds.Error);
            }
        }

        private void ShowList(int entry)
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

                m_Rows[row] = new CodexRow(m_Entries[place], m_EntryStates[place], m_List.NumberAt(row), m_List.IsLocked(row));
            }

            m_Listing = entry;
            m_MenuUI.ShowRows(entry, m_Rows, m_List.Count, m_List.Found, m_List.Total);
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

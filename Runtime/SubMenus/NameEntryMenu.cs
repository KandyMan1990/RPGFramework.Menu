using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Stores;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// Name entry: the name of the character its argument names, made as <see cref="TypedName" /> allows, from the pages of
    /// letters its layout has in the player's language. It always starts from the character's own name, and nothing is kept
    /// until the player confirms, which alone leaves.
    /// </summary>
    internal sealed partial class NameEntryMenu : Menu<INameEntryMenuUI>, INameEntryMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private const string SPACE = " ";

        private readonly IMenuArgsStore     m_ArgsStore;
        private readonly ICharacterDatabase m_Characters;
        private readonly IPartyStore        m_PartyStore;
        private readonly ISaveDataService   m_SaveDataService;
        private readonly IChosenNameStore   m_ChosenNames;

        private ulong     m_Character;
        private TypedName m_Name;

        // Which of the UI's pages shows.
        private int m_Page;

        public NameEntryMenu(INameEntryMenuUI   nameEntryMenuUI,
                             IInputRouter       inputRouter,
                             IMenuModule        menuModule,
                             ISfxPlayer         sfxPlayer,
                             ISystemSoundConfig systemSounds,
                             IVariableMap       variableMap,
                             IMemoryService     memoryService,
                             IChosenMemberStore chosenMember,
                             IMenuArgsStore     argsStore,
                             ICharacterDatabase characters,
                             IPartyStore        partyStore,
                             ISaveDataService   saveDataService,
                             IChosenNameStore   chosenNames) : base(nameEntryMenuUI,
                                                                    inputRouter,
                                                                    menuModule,
                                                                    sfxPlayer,
                                                                    systemSounds,
                                                                    variableMap,
                                                                    memoryService,
                                                                    chosenMember)
        {
            m_ArgsStore       = argsStore;
            m_Characters      = characters;
            m_PartyStore      = partyStore;
            m_SaveDataService = saveDataService;
            m_ChosenNames     = chosenNames;
            m_Character       = 0;
            m_Name            = null;
            m_Page            = 0;

            m_MenuUI.OnLetterChosen += AddLetter;
        }

        // Before the UI enters, which loads the sheet the character's own name is in with its layout's.
        protected override Task OnEnterAsync(Dictionary<string, object> args)
        {
            m_Character = m_ArgsStore.Args.Argument;

            m_Characters.TryGetDefinition(m_Character, out CharacterDefinition character);

#if UNITY_EDITOR
            if (character == null)
            {
                throw new InvalidOperationException($"Name entry was opened on {m_Character:X16}, which no character of the game's Character Database has for its name's hash: whatever opens it gives the character as the menu's argument");
            }
#endif

            m_MenuUI.SetCharacter(m_SaveDataService.PreviewPlaythrough(), m_PartyStore.FindRecord(m_Character), character);

            return base.OnEnterAsync(args);
        }

        protected override Task OnEnterComplete()
        {
            m_Name = new TypedName(m_MenuUI.DefaultName, m_MenuUI.LongestName, m_ChosenNames.MaximumBytes);

            ShowName();

            return base.OnEnterComplete();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                DeleteLast();
            }
            else if (action == MenuActions.Finish)
            {
                PlaySound(m_SystemSounds.Cursor);
                m_MenuUI.FocusConfirm();
            }
            else if (action == MenuActions.PreviousMember)
            {
                StepPage(-1);
            }
            else if (action == MenuActions.NextMember)
            {
                StepPage(1);
            }

            return true;
        }

        void INameEntryMenu.ShowPage(int entry)
        {
            IReadOnlyList<int> pages = m_MenuUI.Pages;

            for (int i = 0; i < pages.Count; i++)
            {
                if (pages[i] == entry)
                {
                    m_Page = i;
                }
            }

            PlaySound(m_SystemSounds.Confirm);
            m_MenuUI.ShowPage(entry);
        }

        void INameEntryMenu.Space()
        {
            AddLetter(SPACE);
        }

        void INameEntryMenu.Delete()
        {
            DeleteLast();
        }

        void INameEntryMenu.Default()
        {
            PlaySound(m_SystemSounds.Confirm);
            m_Name.PutDefaultBack();
            ShowName();
        }

        void INameEntryMenu.Confirm()
        {
            if (!m_Name.Confirm(m_ChosenNames, m_Character))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);
            m_MenuModule.PopMenu().FireAndForget();
        }

        private void AddLetter(string letter)
        {
            if (!m_Name.Add(letter))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);
            ShowName();
        }

        private void DeleteLast()
        {
            PlaySound(m_SystemSounds.Cancel);
            m_Name.DeleteLast();
            ShowName();
        }

        private void StepPage(int step)
        {
            IReadOnlyList<int> pages = m_MenuUI.Pages;

            if (pages.Count < 2)
            {
                return;
            }

            m_Page = (m_Page + step + pages.Count) % pages.Count;

            PlaySound(m_SystemSounds.Cursor);
            m_MenuUI.ShowPage(pages[m_Page]);
        }

        private void ShowName()
        {
            m_MenuUI.ShowName(m_Name.Letters);
        }
    }
}

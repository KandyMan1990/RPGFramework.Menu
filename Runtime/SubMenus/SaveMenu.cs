using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Menu.SharedTypes;

namespace RPGFramework.Menu.SubMenus
{
    internal sealed class SaveMenu : SaveSlotMenu, ISaveMenu
    {
        protected override bool IsSaving => true;

        public SaveMenu(ISaveSlotMenuUI    saveSlotMenuUI,
                        IInputRouter       inputRouter,
                        IMenuModule        menuModule,
                        ISfxPlayer         sfxPlayer,
                        ISystemSoundConfig systemSounds,
                        IVariableMap       variableMap,
                        IMemoryService     memoryService,
                        IChosenMemberStore chosenMember,
                        ISaveDataService   saveDataService) : base(saveSlotMenuUI,
                                                                   inputRouter,
                                                                   menuModule,
                                                                   sfxPlayer,
                                                                   systemSounds,
                                                                   variableMap,
                                                                   memoryService,
                                                                   chosenMember,
                                                                   saveDataService)
        {
        }

        protected override void OnNewSaveChosen()
        {
            if (!m_SaveDataService.TryGetUnusedSaveFileName(out string file))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            Save(file);
        }

        protected override void OnSlotChosen(int index)
        {
            AskToOverwrite(index);
        }

        protected override void OnSaveConfirmed(string file)
        {
            Save(file);
        }

        private void Save(string file)
        {
            if (!m_SaveDataService.TryCommitSave(file))
            {
                AskToSaveAgain(file);
                return;
            }

            PlaySound(m_SystemSounds.SaveGame);

            ShowSlots(file);
        }
    }
}

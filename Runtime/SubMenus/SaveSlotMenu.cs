using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Menu.SharedTypes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RPGFramework.Menu.SubMenus
{
    internal abstract class SaveSlotMenu : Menu<ISaveSlotMenuUI>
    {
        private enum Question
        {
            None,
            Overwrite,
            Delete,
            SaveAgain,
            DeleteAgain
        }

        protected override bool m_HidePreviousUIOnSuspend => true;

        protected readonly ISaveDataService m_SaveDataService;

        protected string[] m_Files;

        private bool[]   m_CanLoad;
        private Question m_Question;
        private string   m_QuestionFile;

        protected abstract bool IsSaving { get; }

        protected SaveSlotMenu(ISaveSlotMenuUI    saveSlotMenuUI,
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
                                                                          chosenMember)
        {
            m_SaveDataService = saveDataService;
            m_Files           = Array.Empty<string>();
            m_CanLoad         = Array.Empty<bool>();

            m_MenuUI.OnSlotChosen       += OnSlotChosen;
            m_MenuUI.OnNewSaveChosen    += OnNewSaveChosen;
            m_MenuUI.OnQuestionAnswered += OnQuestionAnswered;
        }

        protected override Task OnEnterAsync(Dictionary<string, object> args)
        {
            m_MenuUI.SetSaving(IsSaving);

            return base.OnEnterAsync(args);
        }

        protected override Task OnEnterComplete()
        {
            ShowSlots(m_SaveDataService.GetCurrentSaveFileName());

            return base.OnEnterComplete();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                OnBack();
            }
            else if (action == MenuActions.Delete)
            {
                OnDeletePressed();
            }

            return true;
        }

        protected abstract void OnSlotChosen(int index);

        protected virtual void OnNewSaveChosen()
        {
        }

        protected virtual void OnSaveConfirmed(string file)
        {
        }

        protected void AskToOverwrite(int index)
        {
            m_Question     = Question.Overwrite;
            m_QuestionFile = m_Files[index];

            PlaySound(m_SystemSounds.Confirm);
            m_MenuUI.AskToOverwrite();
        }

        /// <summary>Asks whether to try again a save that could not be written.</summary>
        protected void AskToSaveAgain(string file)
        {
            m_Question     = Question.SaveAgain;
            m_QuestionFile = file;

            PlaySound(m_SystemSounds.Error);
            m_MenuUI.AskToSaveAgain();
        }

        /// <summary>
        /// A save written by a newer version of the game holds variables this one does not know, and a damaged one
        /// cannot be read, so neither can be loaded.
        /// </summary>
        protected bool CanLoad(int index)
        {
            bool canLoad = m_CanLoad[index];

            return canLoad;
        }

        protected void ShowSlots(string focusFile)
        {
            SavePreview[] previews = ReadSlots();

            Array.Sort(previews, (a, b) => b.LastWritten.CompareTo(a.LastWritten));

            int focusIndex = -1;

            m_Files   = new string[previews.Length];
            m_CanLoad = new bool[previews.Length];

            for (int i = 0; i < previews.Length; i++)
            {
                SavePreview preview = previews[i];

                if (preview.FileName == focusFile)
                {
                    focusIndex = i;
                }

                m_Files[i]   = preview.FileName;
                m_CanLoad[i] = preview.CanLoad;
            }

            m_MenuUI.SetSlots(previews, focusIndex);
        }

        private SavePreview[] ReadSlots()
        {
            string[]      files = m_SaveDataService.GetListOfSaveFiles();
            SavePreview[] all   = new SavePreview[files.Length];
            int           count = 0;

            for (int i = 0; i < files.Length; i++)
            {
                SavePreview preview = m_SaveDataService.ReadPreview(files[i]);

                // The game writes over its autosaves itself, so the player is offered them to load and never to save over.
                if (!IsSaving || !preview.IsAutosave)
                {
                    all[count++] = preview;
                }
            }

            SavePreview[] slots = new SavePreview[count];

            Array.Copy(all, slots, count);

            return slots;
        }

        private void OnBack()
        {
            PlaySound(m_SystemSounds.Cancel);

            if (m_Question == Question.None)
            {
                m_MenuModule.PopMenu().FireAndForget();
                return;
            }

            m_Question     = Question.None;
            m_QuestionFile = null;

            m_MenuUI.CloseQuestion();
        }

        private void OnDeletePressed()
        {
            if (m_Question != Question.None)
            {
                return;
            }

            int index = m_MenuUI.GetFocusedSlot();

            if (index < 0)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            m_Question     = Question.Delete;
            m_QuestionFile = m_Files[index];

            PlaySound(m_SystemSounds.Confirm);
            m_MenuUI.AskToDelete();
        }

        private void OnQuestionAnswered(bool yes)
        {
            Question question = m_Question;
            string   file     = m_QuestionFile;

            m_Question     = Question.None;
            m_QuestionFile = null;

            if (!yes)
            {
                PlaySound(m_SystemSounds.Cancel);
                return;
            }

            if (question == Question.Delete || question == Question.DeleteAgain)
            {
                Delete(file);
                return;
            }

            OnSaveConfirmed(file);
        }

        private void Delete(string file)
        {
            int index = Array.IndexOf(m_Files, file);

            string focusFile = index + 1 < m_Files.Length ? m_Files[index + 1]
                               : index   > 0              ? m_Files[index - 1]
                                                            : null;

            if (!m_SaveDataService.TryDeleteSave(file))
            {
                m_Question     = Question.DeleteAgain;
                m_QuestionFile = file;

                PlaySound(m_SystemSounds.Error);
                m_MenuUI.AskToDeleteAgain();
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            ShowSlots(focusFile);
        }
    }
}

using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class SaveSlotMenuUI : MenuUI<ISaveSlotMenuUI>, ISaveSlotMenuUI
    {
        private const float UNAVAILABLE_OPACITY = 0.5f;

        private const string SAVE_TITLE_LABEL                = "SaveTitleLabel";
        private const string LOAD_TITLE_LABEL                = "LoadTitleLabel";
        private const string SLOTS_SCROLL_VIEW               = "SlotsScrollView";
        private const string NEW_SAVE_BUTTON                 = "NewSaveBtn";
        private const string QUESTION_PANEL                  = "QuestionPanel";
        private const string OVERWRITE_QUESTION_LABEL        = "OverwriteQuestionLabel";
        private const string DELETE_QUESTION_LABEL           = "DeleteQuestionLabel";
        private const string TRY_AGAIN_QUESTION_LABEL        = "TryAgainQuestionLabel";
        private const string DELETE_TRY_AGAIN_QUESTION_LABEL = "DeleteTryAgainQuestionLabel";
        private const string YES_BUTTON                      = "YesBtn";
        private const string NO_BUTTON                       = "NoBtn";

        event Action<int> ISaveSlotMenuUI.OnSlotChosen
        {
            add => m_OnSlotChosen += value;
            remove => m_OnSlotChosen -= value;
        }

        event Action ISaveSlotMenuUI.OnNewSaveChosen
        {
            add => m_OnNewSaveChosen += value;
            remove => m_OnNewSaveChosen -= value;
        }

        event Action<bool> ISaveSlotMenuUI.OnQuestionAnswered
        {
            add => m_OnQuestionAnswered += value;
            remove => m_OnQuestionAnswered -= value;
        }

        private event Action<int>  m_OnSlotChosen;
        private event Action       m_OnNewSaveChosen;
        private event Action<bool> m_OnQuestionAnswered;

        private VisualElement[]      m_Rows;
        private ISaveSlotElement[][] m_SlotElements;
        private PartyMember[][]      m_SlotMembers;

        [LayoutElement(SAVE_TITLE_LABEL)]
        private Label m_SaveTitleLabel;

        [LayoutElement(LOAD_TITLE_LABEL)]
        private Label m_LoadTitleLabel;

        [LayoutElement(SLOTS_SCROLL_VIEW)]
        private ScrollView m_SlotsScrollView;

        [LayoutElement(NEW_SAVE_BUTTON)]
        private VisualElement m_NewSaveRow;

        [LayoutElement(QUESTION_PANEL)]
        private VisualElement m_QuestionPanel;

        [LayoutElement(OVERWRITE_QUESTION_LABEL)]
        private Label m_OverwriteQuestionLabel;

        [LayoutElement(DELETE_QUESTION_LABEL)]
        private Label m_DeleteQuestionLabel;

        [LayoutElement(TRY_AGAIN_QUESTION_LABEL)]
        private Label m_TryAgainQuestionLabel;

        [LayoutElement(DELETE_TRY_AGAIN_QUESTION_LABEL)]
        private Label m_DeleteTryAgainQuestionLabel;

        [LayoutElement(YES_BUTTON)]
        private VisualElement m_YesBtn;

        [LayoutElement(NO_BUTTON)]
        private VisualElement m_NoBtn;

        private bool                       m_Saving;
        private IReadOnlyList<SavePreview> m_Slots;
        private VisualElement              m_RowAskedAbout;

        private int FirstSlotRow => m_Saving ? 1 : 0;

        protected override VisualElement GetDefaultFocusedElement() => m_Rows.Length > 0 ? m_Rows[0] : null;

        private readonly ICharacterDatabase m_Characters;
        private readonly IStatusDatabase    m_Statuses;
        private readonly IPartyStore        m_Party;

        public SaveSlotMenuUI(IMenuUIProvider      uiProvider,
                              ILocalisationService localisationService,
                              IMarkupService       markupService,
                              ICharacterDatabase   characters,
                              IStatusDatabase      statuses,
                              IPartyStore          party) : base(uiProvider, localisationService, markupService)
        {
            m_Characters   = characters;
            m_Statuses     = statuses;
            m_Party        = party;
            m_Rows         = Array.Empty<VisualElement>();
            m_SlotElements = Array.Empty<ISaveSlotElement[]>();
            m_SlotMembers  = Array.Empty<PartyMember[]>();
            m_Slots        = Array.Empty<SavePreview>();
        }

        protected override void HookupUI()
        {
            m_SaveTitleLabel              = m_UIInstance.Q<Label>(SAVE_TITLE_LABEL);
            m_LoadTitleLabel              = m_UIInstance.Q<Label>(LOAD_TITLE_LABEL);
            m_SlotsScrollView             = m_UIInstance.Q<ScrollView>(SLOTS_SCROLL_VIEW);
            m_NewSaveRow                  = m_UIInstance.Q(NEW_SAVE_BUTTON);
            m_QuestionPanel               = m_UIInstance.Q(QUESTION_PANEL);
            m_OverwriteQuestionLabel      = m_UIInstance.Q<Label>(OVERWRITE_QUESTION_LABEL);
            m_DeleteQuestionLabel         = m_UIInstance.Q<Label>(DELETE_QUESTION_LABEL);
            m_TryAgainQuestionLabel       = m_UIInstance.Q<Label>(TRY_AGAIN_QUESTION_LABEL);
            m_DeleteTryAgainQuestionLabel = m_UIInstance.Q<Label>(DELETE_TRY_AGAIN_QUESTION_LABEL);
            m_YesBtn                      = m_UIInstance.Q(YES_BUTTON);
            m_NoBtn                       = m_UIInstance.Q(NO_BUTTON);

            m_QuestionPanel.style.display = DisplayStyle.None;

            // The layout places it among the slots; it is put back first while saving.
            m_NewSaveRow.RemoveFromHierarchy();
            HookUpRow(m_NewSaveRow, () => m_OnNewSaveChosen?.Invoke());

            m_Selection.LinkRow(new[] { m_YesBtn, m_NoBtn }, true);

            m_Selection.RegisterChosen(m_YesBtn, OnYesChosen);
            m_Selection.RegisterChosen(m_NoBtn, OnNoChosen);
        }

        // A slot's layout is cloned per save once the slots are known, after the sheets load.
        protected override ulong[] GetSheets() =>
            new LocalisedTexts(m_UIInstance, m_UIProvider.SaveSlot.Instantiate()).Sheets;

        protected override void LocaliseUI()
        {
            ShowIf(m_SaveTitleLabel, m_Saving);
            ShowIf(m_LoadTitleLabel, !m_Saving);

            for (int i = 0; i < m_SlotElements.Length; i++)
            {
                ISaveSlotElement[] elements = m_SlotElements[i];

                for (int j = 0; j < elements.Length; j++)
                {
                    elements[j].Show(m_Slots[i], m_LocalisationService);
                }

                PartyMember[] members = m_SlotMembers[i];

                for (int j = 0; j < members.Length; j++)
                {
                    members[j].Show(m_Slots[i], m_Party, m_Characters, m_Statuses, m_LocalisationService);
                }
            }
        }

        void ISaveSlotMenuUI.SetSaving(bool saving)
        {
            m_Saving = saving;
        }

        void ISaveSlotMenuUI.SetSlots(IReadOnlyList<SavePreview> slots, int focusIndex)
        {
            m_Slots = slots;

            m_SlotsScrollView.Clear();
            m_Rows         = new VisualElement[FirstSlotRow + slots.Count];
            m_SlotElements = new ISaveSlotElement[slots.Count][];
            m_SlotMembers  = new PartyMember[slots.Count][];

            if (m_Saving)
            {
                PlaceRow(0, m_NewSaveRow);
            }

            for (int i = 0; i < slots.Count; i++)
            {
                int index = i;

                VisualElement row = AddRow(FirstSlotRow + i, () => m_OnSlotChosen?.Invoke(index));

                m_SlotElements[i] = AddSlotLayout(row, out m_SlotMembers[i]);

                // Still focusable when it cannot be loaded, so choosing it can say no.
                if (!m_Saving && !slots[i].CanLoad)
                {
                    row.style.opacity = UNAVAILABLE_OPACITY;
                }
            }

            m_Selection.LinkColumn(m_Rows, false);

            Localise();

            if (m_Rows.Length > 0)
            {
                m_Rows[focusIndex >= 0 ? FirstSlotRow + focusIndex : 0].Focus();
            }
        }

        int ISaveSlotMenuUI.GetFocusedSlot()
        {
            int row  = Array.IndexOf(m_Rows, m_UIInstance.focusController.focusedElement as VisualElement);
            int slot = row >= FirstSlotRow ? row - FirstSlotRow : -1;

            return slot;
        }

        void ISaveSlotMenuUI.AskToOverwrite()
        {
            Ask(m_OverwriteQuestionLabel);
        }

        void ISaveSlotMenuUI.AskToDelete()
        {
            Ask(m_DeleteQuestionLabel);
        }

        void ISaveSlotMenuUI.AskToSaveAgain()
        {
            Ask(m_TryAgainQuestionLabel);
        }

        void ISaveSlotMenuUI.AskToDeleteAgain()
        {
            Ask(m_DeleteTryAgainQuestionLabel);
        }

        void ISaveSlotMenuUI.CloseQuestion()
        {
            CloseQuestion();
        }

        private void Ask(Label question)
        {
            VisualElement focused = (VisualElement)m_UIInstance.focusController.focusedElement;

            // Asked from the answer to the last question, the cursor has yet to leave it, so the row is still that one's.
            if (focused != m_YesBtn && focused != m_NoBtn)
            {
                m_RowAskedAbout = focused;
            }

            ShowIf(m_OverwriteQuestionLabel, question == m_OverwriteQuestionLabel);
            ShowIf(m_DeleteQuestionLabel, question == m_DeleteQuestionLabel);
            ShowIf(m_TryAgainQuestionLabel, question == m_TryAgainQuestionLabel);
            ShowIf(m_DeleteTryAgainQuestionLabel, question == m_DeleteTryAgainQuestionLabel);

            m_QuestionPanel.style.display = DisplayStyle.Flex;

            m_NoBtn.Focus();
        }

        private void CloseQuestion()
        {
            m_QuestionPanel.style.display = DisplayStyle.None;

            m_RowAskedAbout?.Focus();
        }

        private static void ShowIf(VisualElement element, bool shown)
        {
            element.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private VisualElement AddRow(int index, Action choose)
        {
            VisualElement row = new VisualElement();

            HookUpRow(row, choose);
            PlaceRow(index, row);

            return row;
        }

        private void HookUpRow(VisualElement row, Action choose)
        {
            m_Selection.RegisterChosen(row, choose);
            row.RegisterCallback<FocusInEvent>(_ => m_SlotsScrollView.ScrollTo(row));
        }

        private void PlaceRow(int index, VisualElement row)
        {
            m_Rows[index] = row;
            m_SlotsScrollView.Add(row);
        }

        private ISaveSlotElement[] AddSlotLayout(VisualElement row, out PartyMember[] members)
        {
            TemplateContainer layout = m_UIProvider.SaveSlot.Instantiate();

            row.Add(layout);

            List<VisualElement> descendants = layout.Query<VisualElement>().ToList();
            int                 count       = 0;
            int                 memberCount = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                if ((descendants[i] as ISaveSlotElement) != null)
                {
                    count++;
                }
                else if ((descendants[i] as PartyMember) != null)
                {
                    memberCount++;
                }
            }

            ISaveSlotElement[] elements   = new ISaveSlotElement[count];
            int                next       = 0;
            int                nextMember = 0;

            members = new PartyMember[memberCount];

            for (int i = 0; i < descendants.Count; i++)
            {
                ISaveSlotElement element = descendants[i] as ISaveSlotElement;
                PartyMember      member  = descendants[i] as PartyMember;

                if (element != null)
                {
                    elements[next++] = element;
                }
                else if (member != null)
                {
                    members[nextMember++] = member;
                }
            }

            return elements;
        }

        private void OnYesChosen()
        {
            Answer(true);
        }

        private void OnNoChosen()
        {
            Answer(false);
        }

        private void Answer(bool yes)
        {
            CloseQuestion();

            m_OnQuestionAnswered?.Invoke(yes);
        }
    }
}

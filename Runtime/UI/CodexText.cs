using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The entry's text: a marked-up label for each of its paragraphs its state shows, in order, scrolled back to the top as
    /// it is shown; nothing for one not yet known. Outside the Codex menu's list it is the page, which takes the cursor to be
    /// read, its help line the text <see cref="Help" /> names.
    /// </summary>
    [UxmlElement]
    public sealed partial class CodexText : ScrollView, ICodexSlotElement
    {
        private const string LABEL_CLASS     = "rpg-ui-label";
        private const string PARAGRAPH_CLASS = "rpg-codex-paragraph";

        // A label per paragraph shown so far, the first m_Shown in use.
        private readonly List<MarkupLabel> m_Paragraphs;

        private int m_Shown;

        public CodexText() : base(ScrollViewMode.Vertical)
        {
            m_Paragraphs = new List<MarkupLabel>();
            m_Shown      = 0;

            verticalScrollerVisibility   = ScrollerVisibility.Hidden;
            horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        }

        /// <summary>The key, <c>Sheet/Key</c>, of the help line's text while the page is read.</summary>
        [UxmlAttribute, LocalisationKey]
        public string Help { get; set; }

        void ICodexSlotElement.Show(CodexEntryDefinition entry, byte state, int number, ICodexDatabase codex, ILocalisationService localisation)
        {
            IReadOnlyList<CodexParagraph> paragraphs = entry.Paragraphs;

            m_Shown = 0;

            for (int i = 0; i < paragraphs.Count; i++)
            {
                if (paragraphs[i].Shows(state))
                {
                    Paragraph(m_Shown++).markup = localisation.Get(paragraphs[i].TextKey);
                }
            }

            HideTheRest();
        }

        void ICodexSlotElement.ShowLocked(int number, ILocalisationService localisation)
        {
            m_Shown = 0;

            HideTheRest();
        }

        /// <summary>
        /// Scrolls the text by <paramref name="lines" /> lines of its first paragraph, down for more than 0, no further
        /// than its top or its end, which the scroller's own range does not hold to.
        /// </summary>
        internal void ScrollLines(int lines)
        {
            if (m_Shown == 0)
            {
                return;
            }

            Vector2 line = m_Paragraphs[0].MeasureTextSize("A", 0, MeasureMode.Undefined, 0, MeasureMode.Undefined);
            float   end  = math.max(0f, contentContainer.layout.height - contentViewport.layout.height);
            float   to   = math.clamp(scrollOffset.y + lines * line.y, 0f, end);

            scrollOffset = new Vector2(scrollOffset.x, to);
        }

        private MarkupLabel Paragraph(int index)
        {
            if (index == m_Paragraphs.Count)
            {
                MarkupLabel label = new MarkupLabel();

                label.AddToClassList(LABEL_CLASS);
                label.AddToClassList(PARAGRAPH_CLASS);

                Add(label);
                m_Paragraphs.Add(label);
            }

            MarkupLabel paragraph = m_Paragraphs[index];

            paragraph.style.display = DisplayStyle.Flex;

            return paragraph;
        }

        private void HideTheRest()
        {
            for (int i = m_Shown; i < m_Paragraphs.Count; i++)
            {
                m_Paragraphs[i].style.display = DisplayStyle.None;
            }

            scrollOffset = Vector2.zero;
        }
    }
}

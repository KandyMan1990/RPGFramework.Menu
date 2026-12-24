using RPGFramework.Core.Databases;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// One paragraph of a codex entry's page: its picture above its text, either alone where it has only that, classed as a
    /// link where it leads to an entry; or the line that plays the entry's tutorial, a link too.
    /// </summary>
    internal sealed class CodexParagraphView : VisualElement
    {
        private const string PARAGRAPH_CLASS = "rpg-codex-paragraph";
        private const string PICTURE_CLASS   = "rpg-codex-paragraph-picture";
        private const string TEXT_CLASS      = "rpg-codex-paragraph-text";
        private const string LABEL_CLASS     = "rpg-ui-label";
        private const string LINK_CLASS      = "rpg-codex-link";
        private const string CHOSEN_CLASS    = "rpg-codex-link-chosen";

        private readonly CodexParagraphPicture m_Picture;
        private readonly MarkupLabel           m_Text;

        private ulong m_LeadsTo;
        private ulong m_Tutorial;

        internal CodexParagraphView()
        {
            m_Picture  = new CodexParagraphPicture();
            m_Text     = new MarkupLabel();
            m_LeadsTo  = 0;
            m_Tutorial = 0;

            AddToClassList(PARAGRAPH_CLASS);
            m_Picture.AddToClassList(PICTURE_CLASS);
            m_Text.AddToClassList(LABEL_CLASS);
            m_Text.AddToClassList(TEXT_CLASS);

            Add(m_Picture);
            Add(m_Text);
        }

        /// <summary>The name hash of the entry it leads to; 0 for a paragraph that is no link.</summary>
        internal ulong LeadsTo => m_LeadsTo;

        /// <summary>The name hash of the tutorial it plays; 0 for a paragraph of the entry's own.</summary>
        internal ulong Tutorial => m_Tutorial;

        /// <summary>Where it is on the page, once laid out.</summary>
        internal CodexLinkSpan Span => new CodexLinkSpan(layout.yMin, layout.yMax);

        /// <summary>How high a line of its text is.</summary>
        internal float LineHeight => m_Text.MeasureTextSize("A", 0, MeasureMode.Undefined, 0, MeasureMode.Undefined).y;

        internal void Show(CodexParagraph paragraph, ICodexDatabase codex, ILocalisationService localisation)
        {
            string text = paragraph.TextKey != 0 ? localisation.Get(paragraph.TextKey) : string.Empty;

            Show(text, codex.GetPicture(paragraph), paragraph.LeadsTo, 0);
        }

        /// <summary>Shows the line that plays a tutorial.</summary>
        internal void ShowTutorial(ulong tutorial, string text)
        {
            Show(text, null, 0, tutorial);
        }

        // Its picture is the codex's, destroyed as the page is left, so it is not kept while hidden.
        internal void Hide()
        {
            m_LeadsTo     = 0;
            m_Tutorial    = 0;
            style.display = DisplayStyle.None;

            ShowPicture(null);
            SetChosen(false);
        }

        internal void SetChosen(bool chosen)
        {
            EnableInClassList(CHOSEN_CLASS, chosen);
        }

        private void Show(string text, Sprite picture, ulong leadsTo, ulong tutorial)
        {
            m_LeadsTo     = leadsTo;
            m_Tutorial    = tutorial;
            m_Text.markup = text;

            m_Text.style.display = text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            style.display        = DisplayStyle.Flex;

            ShowPicture(picture);
            EnableInClassList(LINK_CLASS, leadsTo != 0 || tutorial != 0);
            SetChosen(false);
        }

        private void ShowPicture(Sprite picture)
        {
            m_Picture.sprite        = picture;
            m_Picture.style.display = picture == null ? DisplayStyle.None : DisplayStyle.Flex;
        }
    }
}

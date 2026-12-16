using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Hashing;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The member's name: the one the player chose for them, or else as their definition's key gives it in the player's
    /// language; empty for an empty slot.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMemberName : Label, IPartyMemberElement
    {
        /// <summary>The sheet the characters' names are in, such as <c>Characters</c>, which the menu loads.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet
        {
            get => m_Text.Sheet;
            set => m_Text.Sheet = value;
        }

        private const string TEXT = "text";

        private readonly DynamicLocalisedText m_Text;

        // Whether a chosen name shows, the key's binding put aside, and whether the layout has rich text on otherwise.
        private bool m_ShowsChosen;
        private bool m_LayoutsRichText;

        public PartyMemberName()
        {
            m_Text            = new DynamicLocalisedText();
            m_ShowsChosen     = false;
            m_LayoutsRichText = enableRichText;

            SetBinding(TEXT, m_Text);
        }

        void IPartyMemberElement.Show(SavePreview values, int record, CharacterDefinition character, ILocalisationService localisation)
        {
            m_Text.Hash = character == null || string.IsNullOrEmpty(character.NameKey) ? 0UL : Fnv1a64.Hash(character.NameKey);

            ShowChosen(record < 0 || character == null ? null : values.ReadChosenName(values.Read<ulong>(PartyPaths.Character(record))));
        }

        /// <summary>Shows the name the player chose, as they typed it, a tag in it included; null for the key's.</summary>
        internal void ShowChosen(string chosen)
        {
            bool shows = chosen != null;

            if (shows && !m_ShowsChosen)
            {
                m_LayoutsRichText = enableRichText;
                enableRichText    = false;

                ClearBinding(TEXT);
            }
            else if (!shows && m_ShowsChosen)
            {
                enableRichText = m_LayoutsRichText;

                SetBinding(TEXT, m_Text);
            }

            m_ShowsChosen = shows;

            if (shows)
            {
                text = chosen;
            }
        }
    }
}

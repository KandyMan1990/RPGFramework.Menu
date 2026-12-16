using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The name being made in name entry, a place for each letter it may have: those empty classed <c>rpg-empty</c>, and
    /// the one the next letter goes in <c>rpg-next</c>. How many it has is the longest name the game allows.
    /// </summary>
    [UxmlElement]
    public sealed partial class NamePlaces : VisualElement
    {
        private const string PLACES_CLASS = "rpg-name-places";
        private const string PLACE_CLASS  = "rpg-name-place";
        private const string LABEL_CLASS  = "rpg-ui-label";
        private const string EMPTY_CLASS  = "rpg-empty";
        private const string NEXT_CLASS   = "rpg-next";

        private const int LETTERS = 9;

        /// <summary>The most letters a name has.</summary>
        [UxmlAttribute]
        public int Longest
        {
            get => m_Longest;
            set
            {
                m_Longest = value;
                MakePlaces();
            }
        }

        private int m_Longest;

        public NamePlaces()
        {
            AddToClassList(PLACES_CLASS);

            Longest = LETTERS;
        }

        internal void Show(string[] letters)
        {
            for (int i = 0; i < childCount; i++)
            {
                Label place = (Label)this[i];

                place.text = i < letters.Length ? letters[i] : string.Empty;
                place.EnableInClassList(EMPTY_CLASS, i >= letters.Length);
                place.EnableInClassList(NEXT_CLASS, i == letters.Length);
            }
        }

        private void MakePlaces()
        {
            Clear();

            for (int i = 0; i < m_Longest; i++)
            {
                Label place = new Label();

                place.AddToClassList(LABEL_CLASS);
                place.AddToClassList(PLACE_CLASS);
                place.AddToClassList(EMPTY_CLASS);

                Add(place);
            }
        }
    }
}

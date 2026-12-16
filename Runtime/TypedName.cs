using System.Globalization;
using System.Text;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu
{
    /// <summary>
    /// A character's name as the player makes it, letter by letter or typed in a text field, starting from their default. A
    /// letter is what a reader calls one, an accent with the letter it is on. One past the longest name, in letters or in
    /// the bytes a name is kept in, is refused, and a name typed longer is cut.
    /// </summary>
    internal sealed class TypedName
    {
        private readonly int    m_Longest;
        private readonly int    m_MaximumBytes;
        private readonly string m_Default;

        private string m_Text;

        /// <param name="defaultName">The character's own name in the player's language, shown cut to the longest.</param>
        /// <param name="longest">The most letters a name has.</param>
        /// <param name="maximumBytes">The most bytes a name is kept in, as UTF-8 text.</param>
        internal TypedName(string defaultName, int longest, int maximumBytes)
        {
            m_Longest      = longest;
            m_MaximumBytes = maximumBytes;
            m_Default      = Fit(defaultName);
            m_Text         = m_Default;
        }

        /// <summary>The name so far, as a text field starts from it.</summary>
        internal string Text => m_Text;

        /// <summary>The name so far, a letter each.</summary>
        internal string[] Letters => LettersOf(m_Text);

        /// <summary>Adds a letter at the end; false where it does not fit, the name unchanged.</summary>
        internal bool Add(string letter)
        {
            string longer = m_Text + letter;

            if (!Fits(longer))
            {
                return false;
            }

            m_Text = longer;

            return true;
        }

        /// <summary>
        /// Puts what was typed in a text field in the name's place: any character but control ones and line breaks, as many
        /// whole letters as fit.
        /// </summary>
        internal void Replace(string typed)
        {
            StringBuilder kept = new StringBuilder(typed.Length);

            for (int i = 0; i < typed.Length; i++)
            {
                if (!IsControlOrLineBreak(typed[i]))
                {
                    kept.Append(typed[i]);
                }
            }

            m_Text = Fit(kept.ToString());
        }

        /// <summary>Takes the last letter off, if there is one.</summary>
        internal void DeleteLast()
        {
            int[] starts = StringInfo.ParseCombiningCharacters(m_Text);

            if (starts.Length > 0)
            {
                m_Text = m_Text.Substring(0, starts[starts.Length - 1]);
            }
        }

        /// <summary>Puts the default back.</summary>
        internal void PutDefaultBack()
        {
            m_Text = m_Default;
        }

        /// <summary>
        /// Keeps the name for <paramref name="character" />; false for an empty or blank one, nothing kept. The default is
        /// kept as no name chosen, so it follows the player's language.
        /// </summary>
        internal bool Confirm(IChosenNameStore names, ulong character)
        {
            if (string.IsNullOrWhiteSpace(m_Text))
            {
                return false;
            }

            if (m_Text == m_Default)
            {
                names.ClearName(character);
            }
            else
            {
                names.SetName(character, m_Text);
            }

            return true;
        }

        /// <summary>The letters of <paramref name="text" />, each with any accents on it.</summary>
        internal static string[] LettersOf(string text)
        {
            int[]    starts  = StringInfo.ParseCombiningCharacters(text);
            string[] letters = new string[starts.Length];

            for (int i = 0; i < starts.Length; i++)
            {
                int end = i < starts.Length - 1 ? starts[i + 1] : text.Length;

                letters[i] = text.Substring(starts[i], end - starts[i]);
            }

            return letters;
        }

        private static bool IsControlOrLineBreak(char character)
        {
            UnicodeCategory category = char.GetUnicodeCategory(character);

            return category == UnicodeCategory.Control ||
                   category == UnicodeCategory.LineSeparator ||
                   category == UnicodeCategory.ParagraphSeparator;
        }

        private string Fit(string name)
        {
            string[] letters = LettersOf(name);
            string   fitted  = string.Empty;

            for (int i = 0; i < letters.Length && Fits(fitted + letters[i]); i++)
            {
                fitted += letters[i];
            }

            return fitted;
        }

        private bool Fits(string name)
        {
            int letters = StringInfo.ParseCombiningCharacters(name).Length;
            int bytes   = Encoding.UTF8.GetByteCount(name);

            return letters <= m_Longest && bytes <= m_MaximumBytes;
        }
    }
}

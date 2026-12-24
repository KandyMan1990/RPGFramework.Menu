using RPGFramework.Core.UI;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// What a menu's help line says, in the current language: any text, or the description of something with an effect,
    /// whose <c>{Amount}</c> shows the numbers the effect is given.
    /// </summary>
    public readonly struct MenuHelp
    {
        private readonly string m_Text;
        private readonly bool   m_DescribesAnEffect;
        private readonly long   m_FirstArgument;
        private readonly long   m_SecondArgument;

        public MenuHelp(string text)
        {
            m_Text              = text;
            m_DescribesAnEffect = false;
            m_FirstArgument     = 0;
            m_SecondArgument    = 0;
        }

        /// <param name="description">The description's text, its commands as written.</param>
        /// <param name="firstArgument">The first number its effect is given.</param>
        /// <param name="secondArgument">The second.</param>
        public MenuHelp(string description, long firstArgument, long secondArgument)
        {
            m_Text              = description;
            m_DescribesAnEffect = true;
            m_FirstArgument     = firstArgument;
            m_SecondArgument    = secondArgument;
        }

        public static implicit operator MenuHelp(string text) => new MenuHelp(text);

        internal void ShowOn(MarkupLabel line)
        {
            if (m_DescribesAnEffect)
            {
                line.ShowDescription(m_Text, m_FirstArgument, m_SecondArgument);
            }
            else
            {
                line.markup = m_Text;
            }
        }
    }
}

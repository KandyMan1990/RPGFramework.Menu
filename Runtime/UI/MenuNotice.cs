using System;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// A box that says one thing over a menu and waits for a press: what came of an item used or a spell cast, or whatever a
    /// game's own menu shows in it. It covers the menu, so the pointer reaches nothing beneath, and holds the cursor while it
    /// shows, so nothing in the menu takes the press that closes it. The last element of its layout, hidden until the menu
    /// has something to say.
    /// </summary>
    [UxmlElement]
    public sealed partial class MenuNotice : VisualElement
    {
        private const string NOTICE_CLASS    = "rpg-notice";
        private const string BOX_CLASS       = "rpg-notice-box";
        private const string LABEL_CLASS     = "rpg-ui-label";
        private const string TEXT_CLASS      = "rpg-notice-text";
        private const float  DEFAULT_SECONDS = 10f;

        private readonly MarkupLabel                 m_Text;
        private readonly IVisualElementScheduledItem m_Timer;

        private float m_SecondsLeft;

        /// <summary>The player pressed Confirm or clicked.</summary>
        internal event Action Confirmed;

        /// <summary>Its time ran out.</summary>
        internal event Action TimedOut;

        public MenuNotice()
        {
            VisualElement box = new VisualElement();

            m_Text  = new MarkupLabel();
            m_Timer = schedule.Execute(Tick).Every(0);
            Seconds = DEFAULT_SECONDS;

            m_Timer.Pause();

            focusable = true;

            AddToClassList(NOTICE_CLASS);
            box.AddToClassList(BOX_CLASS);
            m_Text.AddToClassList(LABEL_CLASS);
            m_Text.AddToClassList(TEXT_CLASS);

            box.Add(m_Text);
            hierarchy.Add(box);

            RegisterCallback<NavigationSubmitEvent>(_ => Confirmed?.Invoke());
            RegisterCallback<ClickEvent>(_ => Confirmed?.Invoke());
        }

        /// <summary>How many seconds it waits before it closes by itself; 0 to wait for a press however long.</summary>
        [UxmlAttribute]
        public float Seconds { get; set; }

        /// <summary>Shows a text, the cursor on it.</summary>
        /// <param name="text">The text as written, its commands and all.</param>
        /// <param name="name">Whom it is about, for <c>{Name}</c>; null for no one.</param>
        /// <param name="firstAmount">The number <c>{Amount}</c> shows.</param>
        /// <param name="secondAmount">The number <c>{Amount 2}</c> shows.</param>
        internal void Show(string text, string name, long firstAmount, long secondAmount)
        {
            m_Text.ShowNotice(text, name, firstAmount, secondAmount);

            style.display = DisplayStyle.Flex;

            Focus();

            if (Seconds > 0f)
            {
                m_SecondsLeft = Seconds;

                m_Timer.Resume();
            }
        }

        internal void Hide()
        {
            m_Timer.Pause();

            style.display = DisplayStyle.None;
        }

        private void Tick()
        {
            m_SecondsLeft -= FrameTime.Unscaled;

            if (m_SecondsLeft <= 0f)
            {
                m_Timer.Pause();

                TimedOut?.Invoke();
            }
        }
    }
}

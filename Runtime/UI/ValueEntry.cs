using System;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// An entry holding one of several values, shown at its right, which left and right step: each of the Config menu's
    /// display settings. It stands on its own in the layout, in nothing that would be left behind, as its menu takes it out
    /// where the machine has no such setting.
    /// </summary>
    public abstract class ValueEntry : MenuEntry
    {
        private const string VALUE_ENTRY_CLASS = "rpg-menu-value-entry";
        private const string VALUE_CLASS       = "rpg-menu-value";
        private const string LABEL_CLASS       = "rpg-ui-label";

        /// <summary>Raised with -1 or 1 as the player steps to the value before or after.</summary>
        internal event Action<int> Stepped;

        /// <summary>The key, <c>Sheet/Key</c>, of each value it shows in words.</summary>
        internal virtual string[] ValueKeys => Array.Empty<string>();

        private readonly Label m_Value;

        private protected ValueEntry()
        {
            m_Value = new Label { pickingMode = PickingMode.Ignore, focusable = false };

            m_Value.AddToClassList(LABEL_CLASS);
            m_Value.AddToClassList(VALUE_CLASS);

            AddToClassList(VALUE_ENTRY_CLASS);
            Add(m_Value);

            RegisterCallback<NavigationMoveEvent>(OnNavigate);
        }

        internal void ShowValue(string value)
        {
            m_Value.text = value;
        }

        private void OnNavigate(NavigationMoveEvent evt)
        {
            if (evt.direction == NavigationMoveEvent.Direction.Left)
            {
                Stepped?.Invoke(-1);
            }
            else if (evt.direction == NavigationMoveEvent.Direction.Right)
            {
                Stepped?.Invoke(1);
            }
        }
    }
}

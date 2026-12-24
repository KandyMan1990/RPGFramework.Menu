using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// A name picked from what the project has, read as the pointer or the focus comes to it: the Game Data window keeps a tab
    /// as it was while another is worked in, and a tutorial has a picker a step. One no longer there shows as written, and the
    /// export refuses it.
    /// </summary>
    internal sealed class TutorialPicker : DropdownField
    {
        private readonly SerializedProperty   m_Property;
        private readonly Func<List<string>>   m_Choices;
        private readonly Func<string, string> m_NameOf;

        /// <param name="property">The string it writes.</param>
        /// <param name="read">What to offer.</param>
        /// <param name="nameOf">The name one of them stands for, once read; null where each is the name itself.</param>
        internal TutorialPicker(SerializedProperty property, Func<List<string>> read, Func<string, string> nameOf)
            : base(property.displayName)
        {
            m_Property = property;
            m_Choices  = read;
            m_NameOf   = nameOf;
            tooltip    = property.tooltip;

            AddToClassList(alignedFieldUssClassName);
            Show();

            RegisterCallback<PointerEnterEvent>(_ => ReadChoices());
            RegisterCallback<FocusInEvent>(_ => ReadChoices());
            this.RegisterValueChangedCallback(Choose);
            this.TrackPropertyValue(property, _ => Show());
        }

        private void ReadChoices()
        {
            choices = m_Choices();
        }

        private void Choose(ChangeEvent<string> changed)
        {
            m_Property.stringValue = m_NameOf == null ? changed.newValue : m_NameOf(changed.newValue);
            m_Property.serializedObject.ApplyModifiedProperties();

            Show();
        }

        private void Show()
        {
            SetValueWithoutNotify(m_Property.stringValue);
        }
    }
}

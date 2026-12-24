using UnityEngine;

namespace RPGFramework.Menu.Editor
{
    /// <summary>Marks a string as the menu a tutorial opens, picked from those it can.</summary>
    internal sealed class TutorialMenuAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Marks a string as what a tutorial's menu is opened on, picked as that menu declares it: a number, or a character's, a
    /// shop's or a codex page's name.
    /// </summary>
    internal sealed class TutorialArgumentAttribute : PropertyAttribute
    {
    }

    /// <summary>Marks a string as the codex entry a tutorial belongs to, picked from the codex's, or none.</summary>
    internal sealed class TutorialCodexEntryAttribute : PropertyAttribute
    {
    }

    /// <summary>Marks a string as the save a tutorial plays on, picked from the project's scenarios.</summary>
    internal sealed class TutorialSaveAttribute : PropertyAttribute
    {
    }
}

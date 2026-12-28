using System.Diagnostics;
using UnityEngine;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// Marks a <c>string</c> as a menu's name, which the UI Builder offers from the menus declared with
    /// <see cref="MenuNameAttribute" />, empty for none. Left out of a player build: only the editor reads it.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    internal sealed class DeclaredMenuNameAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Marks a <c>string</c> as a command's name, which the UI Builder offers from the commands declared with
    /// <see cref="MenuCommandAttribute" />, empty for none. Left out of a player build: only the editor reads it.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    internal sealed class DeclaredMenuCommandAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Marks a <c>string</c> as an item kind's name, which the UI Builder offers from the kinds the project's item
    /// databases declare, empty for none. Left out of a player build: only the editor reads it.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    internal sealed class DeclaredItemKindAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Marks a <c>string</c> as a codex category's name, which the UI Builder offers from the categories the project's
    /// Codex Database declares, empty for none. Left out of a player build: only the editor reads it.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    internal sealed class DeclaredCodexCategoryAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Marks a <c>string</c> as a quality level's name, which the UI Builder offers from the project's, empty for none. Left
    /// out of a player build: only the editor reads it.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    internal sealed class DeclaredQualityLevelAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Marks a <c>string</c> as the name of points a battle gives, which the UI Builder offers from those the project's enemy
    /// databases declare. Left out of a player build: only the editor reads it.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    internal sealed class DeclaredSpoilsPointsAttribute : PropertyAttribute
    {
    }
}

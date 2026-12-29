using System.Threading;
using System.Threading.Tasks;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using System;
using UnityEngine;
#endif

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>What a tutorial says, over the menus.</summary>
    internal interface ITutorialWords
    {
        /// <summary>
        /// Shows a step's words in a message window in <paramref name="container" />, done once the player has read them and the
        /// window has closed, or once <paramref name="close" /> is cancelled and it has.
        /// </summary>
        /// <param name="words">The step.</param>
        /// <param name="sheets">The sheets its words need, by their names' hashes, loaded while they show but for any a menu has loaded.</param>
        /// <param name="container">What the window is shown in, over everything already there.</param>
        /// <param name="close">Closes the window, read or not.</param>
        Task ShowAsync(TutorialStep words, ulong[] sheets, VisualElement container, CancellationToken close);

        /// <summary>The player's press: finishes the typing, where the game lets it, or goes on.</summary>
        void Press();

#if UNITY_EDITOR
        /// <summary>
        /// Authoring only. Raised as the author drops the words somewhere else, with their window's top left corner; they can
        /// be dragged only while something listens.
        /// </summary>
        event Action<Vector2Int> Dropped;
#endif
    }
}

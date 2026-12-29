using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>Words showing until a press or their tutorial ends, written to the game's log.</summary>
    internal sealed class FakeTutorialWords : ITutorialWords
    {
        private event Action<Vector2Int> m_Dropped;

        private readonly List<string> m_Log;

        private TaskCompletionSource<bool> m_Read;

        internal FakeTutorialWords(List<string> log)
        {
            m_Log  = log;
            m_Read = null;
        }

        event Action<Vector2Int> ITutorialWords.Dropped
        {
            add => m_Dropped += value;
            remove => m_Dropped -= value;
        }

        /// <summary>The author lets go of the words there.</summary>
        internal void Drop(Vector2Int position)
        {
            m_Dropped?.Invoke(position);
        }

        /// <summary>The sheets the words last shown needed.</summary>
        internal ulong[] Sheets { get; private set; }

        async Task ITutorialWords.ShowAsync(TutorialStep words, ulong[] sheets, VisualElement container, CancellationToken close)
        {
            m_Read = new TaskCompletionSource<bool>();
            Sheets = sheets;

            m_Log.Add($"words {words.Name}");

            using (close.Register(() => m_Read.TrySetResult(false)))
            {
                await m_Read.Task;
            }

            m_Log.Add("words close");
        }

        void ITutorialWords.Press()
        {
            m_Read?.TrySetResult(true);
        }
    }
}

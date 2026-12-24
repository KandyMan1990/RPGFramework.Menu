using System.Collections.Generic;

namespace RPGFramework.Menu
{
    /// <summary>The links followed since the player began to read, which Cancel goes back along, the last first.</summary>
    internal sealed class CodexTrail
    {
        private readonly List<CodexStep> m_Steps;

        internal CodexTrail()
        {
            m_Steps = new List<CodexStep>();
        }

        /// <summary>Remembers the page a link is followed from.</summary>
        internal void Follow(CodexStep from)
        {
            m_Steps.Add(from);
        }

        /// <summary>Takes the page the last link was followed from; false once back at the page reading began on.</summary>
        internal bool TryGoBack(out CodexStep to)
        {
            int last = m_Steps.Count - 1;

            if (last < 0)
            {
                to = default;

                return false;
            }

            to = m_Steps[last];
            m_Steps.RemoveAt(last);

            return true;
        }

        /// <summary>Forgets every link followed, as the player begins to read from the list.</summary>
        internal void Clear()
        {
            m_Steps.Clear();
        }
    }
}

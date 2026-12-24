namespace RPGFramework.Menu.Tutorials
{
    /// <summary>The tutorials a tutorial file holds.</summary>
    internal sealed class TutorialDatabase : ITutorialDatabase
    {
        private readonly float                m_SecondsBetweenPresses;
        private readonly TutorialDefinition[] m_Tutorials;

        internal TutorialDatabase(float secondsBetweenPresses, TutorialDefinition[] tutorials)
        {
            m_SecondsBetweenPresses = secondsBetweenPresses;
            m_Tutorials             = tutorials;
        }

        float ITutorialDatabase.SecondsBetweenPresses => m_SecondsBetweenPresses;

        bool ITutorialDatabase.TryGetDefinition(ulong tutorial, out TutorialDefinition definition)
        {
            for (int i = 0; i < m_Tutorials.Length; i++)
            {
                if (m_Tutorials[i].Tutorial == tutorial)
                {
                    definition = m_Tutorials[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        ulong ITutorialDatabase.FindFor(ulong codexEntry)
        {
            for (int i = 0; i < m_Tutorials.Length; i++)
            {
                if (m_Tutorials[i].CodexEntry == codexEntry)
                {
                    return m_Tutorials[i].Tutorial;
                }
            }

            return 0;
        }
    }
}

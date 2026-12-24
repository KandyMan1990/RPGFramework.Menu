using System;
using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>Reads the tutorial file afresh for every caller, keeping nothing.</summary>
    internal sealed class TutorialDatabaseLoader : ITutorialDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;

#if UNITY_EDITOR
        private ITutorialDatabase m_Rehearsed;
#endif

        public TutorialDatabaseLoader(IStreamingAssetLoader streamingAssets)
        {
            m_StreamingAssets = streamingAssets;

#if UNITY_EDITOR
            m_Rehearsed = null;
#endif
        }

#if UNITY_EDITOR
        /// <summary>Authoring only. The tutorials as the Game Data window has them, given to the next caller in place of the file's.</summary>
        internal void Rehearse(ITutorialDatabase tutorials)
        {
            m_Rehearsed = tutorials;
        }
#endif

        async Task<ITutorialDatabase> ITutorialDatabaseLoader.LoadAsync()
        {
#if UNITY_EDITOR
            if (m_Rehearsed != null)
            {
                ITutorialDatabase rehearsed = m_Rehearsed;

                m_Rehearsed = null;

                return rehearsed;
            }
#endif

            byte[] file = await m_StreamingAssets.LoadAsync(TutorialFile.Location);

            // The codex asks whether an entry has one, in a game that may have none.
            return file == null ? new TutorialDatabase(0f, Array.Empty<TutorialDefinition>()) : TutorialFile.Read(file);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>A codex of no entries, which writes to the game's log as it is read.</summary>
    internal sealed class FakeCodex : ICodexDatabaseLoader, ICodexDatabase
    {
        private readonly List<string> m_Log;

        internal FakeCodex(List<string> log)
        {
            m_Log = log;
        }

        Task<ICodexDatabase> ICodexDatabaseLoader.LoadAsync()
        {
            m_Log.Add("codex read");

            return Task.FromResult<ICodexDatabase>(this);
        }

        string[] ICodexDatabase.SheetNames => Array.Empty<string>();

        IReadOnlyList<CodexEntryDefinition> ICodexDatabase.Entries => Array.Empty<CodexEntryDefinition>();

        CodexCategoryDefinition ICodexDatabase.GetCategory(ulong category) => null;

        Sprite ICodexDatabase.GetPicture(ulong entry) => null;

        Sprite ICodexDatabase.GetPicture(CodexParagraph paragraph) => null;

        void ICodexDatabase.ReleasePictures(CodexEntryDefinition entry)
        {
        }

        void IDisposable.Dispose() => m_Log.Add("codex let go");
    }
}

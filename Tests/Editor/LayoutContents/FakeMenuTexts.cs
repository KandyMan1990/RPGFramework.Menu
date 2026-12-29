using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor.Dialogue;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// The project's texts, every key held, or only those named, and nothing wrong with any until a test takes one away, or gives one a problem as
    /// marked-up text, a command, which is a problem in text shown as written, or a word it shows.
    /// </summary>
    internal sealed class FakeMenuTexts : IMenuTextValidator
    {
        internal const string PROBLEM = "en-GB: {Wait} is not for a menu's text";
        internal const string COMMAND = "en-GB: it holds a command";

        private readonly Dictionary<string, string> m_Problems;
        private readonly Dictionary<string, string> m_PlainProblems;
        private readonly Dictionary<string, string> m_KeysShown;
        private readonly HashSet<string>            m_Missing;
        private readonly string[]                   m_Held;

        /// <param name="held">The only keys held; every one when none is named.</param>
        internal FakeMenuTexts(params string[] held)
        {
            m_Held          = held;
            m_Problems      = new Dictionary<string, string>();
            m_PlainProblems = new Dictionary<string, string>();
            m_KeysShown     = new Dictionary<string, string>();
            m_Missing       = new HashSet<string>();
        }

        internal void TakeAway(string key)
        {
            m_Missing.Add(key);
        }

        internal void GiveAProblem(string key)
        {
            m_Problems[key] = PROBLEM;
        }

        internal void GiveACommand(string key)
        {
            m_PlainProblems[key] = COMMAND;
        }

        internal void GiveAWord(string key, string shown)
        {
            m_KeysShown[key] = shown;
        }

        bool IMenuTextValidator.Holds(string key) => (m_Held.Length == 0 || Array.IndexOf(m_Held, key) >= 0) && !m_Missing.Contains(key);

        string[] IMenuTextValidator.Problems(string key) => Of(m_Problems, key);

        string[] IMenuTextValidator.MessageProblems(string key) => Of(m_Problems, key);

        string[] IMenuTextValidator.PlainProblems(string key) => Of(m_PlainProblems, key);

        string[] IMenuTextValidator.KeysShown(string key) => Of(m_KeysShown, key);

        private static string[] Of(Dictionary<string, string> texts, string key)
        {
            return texts.TryGetValue(key, out string found) ? new[] { found } : Array.Empty<string>();
        }
    }
}

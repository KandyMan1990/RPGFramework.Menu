using System;
using RPGFramework.Localisation.Editor;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>One page of letters, <see cref="KEY" />, A to C in English and É too in French.</summary>
    internal sealed class FakeLetters : ILocalisationFiles
    {
        internal const string KEY = "Letters/Capitals";

        private const string FRENCH = "fr-FR";

        Type ILocalisationFiles.MasterType => throw new NotSupportedException();

        string[] ILocalisationFiles.Languages => new[] { "en-GB", FRENCH };

        string[] ILocalisationFiles.GenerateProblems(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.IsGenerated(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.Generate(ScriptableObject master) => throw new NotSupportedException();

        string[] ILocalisationFiles.GenerateForBuild(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.HasKey(string key) => throw new NotSupportedException();

        bool ILocalisationFiles.HasSheet(string sheet) => throw new NotSupportedException();

        bool ILocalisationFiles.TryGetText(string key, string language, out string text)
        {
            text = language == FRENCH ? "AB C\nÉ" : "AB C";

            return key == KEY;
        }
    }
}

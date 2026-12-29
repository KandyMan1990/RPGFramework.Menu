using System;
using System.Threading.Tasks;
using RPGFramework.Localisation;

namespace RPGFramework.Menu.Tests
{
    /// <summary>English, every sheet loaded at once and every key's text empty.</summary>
    internal sealed class FakeLocalisation : ILocalisationService
    {
        event Action<string> ILocalisationService.OnLanguageChanged
        {
            add { }
            remove { }
        }

        string ILocalisationService.CurrentLanguage => "en-GB";

        Task ILocalisationService.InitialiseAsync() => Task.CompletedTask;

        Task ILocalisationService.SetCurrentLanguage(string language) => throw new NotSupportedException();

        Task<string[]> ILocalisationService.GetAllLanguages() => throw new NotSupportedException();

        Task ILocalisationService.LoadNewLocalisationDataAsync(string sheetName) => Task.CompletedTask;

        Task ILocalisationService.LoadNewLocalisationDataAsync(string[] sheetNames) => Task.CompletedTask;

        Task ILocalisationService.LoadNewLocalisationDataAsync(ulong[] sheets) => Task.CompletedTask;

        bool ILocalisationService.IsLoaded(string sheetName) => true;

        bool ILocalisationService.IsLoaded(ulong sheet) => true;

        void ILocalisationService.UnloadLocalisationData(string sheetName)
        {
        }

        void ILocalisationService.UnloadLocalisationData(string[] sheetNames)
        {
        }

        void ILocalisationService.UnloadLocalisationData(ulong[] sheets)
        {
        }

        void ILocalisationService.UnloadAllLocalisationData()
        {
        }

        string ILocalisationService.Get(string key) => string.Empty;

        string ILocalisationService.Get(ulong key) => string.Empty;

        bool ILocalisationService.TryGet(string key, out string value)
        {
            value = string.Empty;

            return true;
        }

        bool ILocalisationService.TryGet(ulong key, out string value)
        {
            value = string.Empty;

            return true;
        }
    }
}

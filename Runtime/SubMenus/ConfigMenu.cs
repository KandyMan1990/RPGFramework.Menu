using System;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Display;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.Settings;
using RPGFramework.Core.Store;
using RPGFramework.Localisation;
using RPGFramework.Menu.SharedTypes;
using UnityEngine;

namespace RPGFramework.Menu.SubMenus
{
    internal sealed class ConfigMenu : Menu<IConfigMenuUI>, IConfigMenu, IUpdatable
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly ISettingsService     m_SettingsService;
        private readonly ISettingsStore       m_SettingsStore;
        private readonly ILocalisationService m_LocalisationService;
        private readonly IMusicPlayer         m_MusicPlayer;
        private readonly IDisplayService      m_Display;

        // The window as the rows last showed it.
        private bool       m_ShownFullScreen;
        private Vector2Int m_ShownSize;

        public ConfigMenu(IMenuModule          menuModule,
                          IConfigMenuUI        configMenuUI,
                          IInputRouter         inputRouter,
                          ISettingsService     settingsService,
                          ISettingsStore       settingsStore,
                          ILocalisationService localisationService,
                          IMusicPlayer         musicPlayer,
                          IDisplayService      display,
                          ISfxPlayer           sfxPlayer,
                          ISystemSoundConfig   systemSounds,
                          IVariableMap         variableMap,
                          IMemoryService       memoryService,
                          IChosenMemberStore   chosenMember) : base(configMenuUI,
                                                                    inputRouter,
                                                                    menuModule,
                                                                    sfxPlayer,
                                                                    systemSounds,
                                                                    variableMap,
                                                                    memoryService,
                                                                    chosenMember)
        {
            m_SettingsService     = settingsService;
            m_SettingsStore       = settingsStore;
            m_LocalisationService = localisationService;
            m_MusicPlayer         = musicPlayer;
            m_Display             = display;
            m_ShownFullScreen     = false;
            m_ShownSize           = Vector2Int.zero;

            m_MenuUI.OnLanguageChanged           += OnLanguageChanged;
            m_MenuUI.OnSliderStepped             += OnSliderStepped;
            m_MenuUI.OnMusicVolumeChanged        += OnMusicVolumeChanged;
            m_MenuUI.OnSfxVolumeChanged          += OnSfxVolumeChanged;
            m_MenuUI.OnBattleMessageSpeedChanged += OnBattleMessageSpeedChanged;
            m_MenuUI.OnFieldMessageSpeedChanged  += OnFieldMessageSpeedChanged;
            m_MenuUI.OnFullScreenStepped         += OnFullScreenStepped;
            m_MenuUI.OnResolutionStepped         += OnResolutionStepped;
            m_MenuUI.OnFrameRateStepped          += OnFrameRateStepped;
            m_MenuUI.OnGraphicsStepped           += OnGraphicsStepped;
            m_MenuUI.OnEntriesFound              += ShowDisplay;
        }

        protected override Task OnEnterComplete()
        {
            SetSliders();
            UpdateManager.RegisterUpdatable(this);

            return base.OnEnterComplete();
        }

        protected override Task OnSuspendAsync(bool hideUI)
        {
            UpdateManager.UnregisterUpdatable(this);

            return base.OnSuspendAsync(hideUI);
        }

        protected override Task OnResumeAsync()
        {
            UpdateManager.RegisterUpdatable(this);

            return base.OnResumeAsync();
        }

        protected override Task OnExitAsync()
        {
            UpdateManager.UnregisterUpdatable(this);

            m_SettingsService.Commit();

            return base.OnExitAsync();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                PlaySound(m_SystemSounds.Cancel);
                m_MenuModule.PopMenu().FireAndForget();
            }

            return true;
        }

        // The player can fill the screen, or leave it, by keys of the machine's own.
        void IUpdatable.Update()
        {
            if (m_Display.IsFullScreen != m_ShownFullScreen || m_Display.Size != m_ShownSize)
            {
                ShowWindow();
            }
        }

        private void OnLanguageChanged(int direction)
        {
            PlaySound(m_SystemSounds.Cursor);

            async Task Run()
            {
                string   currentLanguage    = m_LocalisationService.CurrentLanguage;
                string[] availableLanguages = await m_LocalisationService.GetAllLanguages();

                int index = Array.IndexOf(availableLanguages, currentLanguage);
                index = (index + availableLanguages.Length + direction) % availableLanguages.Length;

                string newLanguage = availableLanguages[index];

                await m_LocalisationService.SetCurrentLanguage(newLanguage);

                m_SettingsStore.SetLanguage(newLanguage);

                m_MenuUI.RefreshLocalisation();
            }

            Run().FireAndForget();
        }

        private void OnSliderStepped()
        {
            PlaySound(m_SystemSounds.Cursor);
        }

        private void OnMusicVolumeChanged(float value)
        {
            m_SettingsStore.SetMusicVolume(value);

            m_MusicPlayer.SetVolume(value);
        }

        private void OnSfxVolumeChanged(float value)
        {
            m_SettingsStore.SetSfxVolume(value);

            m_SfxPlayer.SetVolume(value);
        }

        private void OnBattleMessageSpeedChanged(float value)
        {
            m_SettingsStore.SetBattleMessageSpeed(value);
        }

        private void OnFieldMessageSpeedChanged(float value)
        {
            m_SettingsStore.SetFieldMessageSpeed(value);
        }

        private void OnFullScreenStepped()
        {
            PlaySound(m_SystemSounds.Cursor);

            if (m_Display.IsFullScreen)
            {
                m_Display.SetWindow(DisplayChoices.LargestWindow(m_Display, m_MenuUI.GetWindowSizes()));
            }
            else
            {
                m_Display.SetFullScreen();
            }

            ShowWindow();
        }

        private void OnResolutionStepped(int direction)
        {
            Vector2Int[] sizes = DisplayChoices.SizesOn(m_Display, m_MenuUI.GetWindowSizes());
            Vector2Int   size  = DisplayChoices.StepSize(sizes, m_Display.Size, direction);

            if (size == m_Display.Size)
            {
                return;
            }

            PlaySound(m_SystemSounds.Cursor);

            if (m_Display.IsFullScreen)
            {
                m_Display.SetFullScreen(size);
            }
            else
            {
                m_Display.SetWindow(size);
            }

            ShowWindow();
        }

        private void OnFrameRateStepped(int direction)
        {
            ushort[] rates = DisplayChoices.RatesOn(m_Display, m_MenuUI.GetFrameRates());
            ushort   rate  = DisplayChoices.StepRate(rates, m_SettingsStore.FrameRate, direction);

            if (rate == m_SettingsStore.FrameRate)
            {
                return;
            }

            PlaySound(m_SystemSounds.Cursor);

            m_SettingsStore.SetFrameRate(rate);
            m_Display.SetFrameRate(rate);
            m_MenuUI.ShowFrameRate(rate);
        }

        private void OnGraphicsStepped(int direction)
        {
            string[] levels = DisplayChoices.LevelsOn(m_Display, m_MenuUI.GetGraphicsLevels());
            string   level  = DisplayChoices.StepLevel(levels, m_Display.Level, direction);

            if (level == m_Display.Level)
            {
                return;
            }

            PlaySound(m_SystemSounds.Cursor);

            m_Display.SetLevel(level);
            m_MenuUI.ShowGraphicsLevel(level);
        }

        private void ShowDisplay()
        {
            ShowWindow();

            m_MenuUI.ShowFrameRate(m_SettingsStore.FrameRate);
            m_MenuUI.ShowGraphicsLevel(m_Display.Level);
        }

        private void ShowWindow()
        {
            m_ShownFullScreen = m_Display.IsFullScreen;
            m_ShownSize       = m_Display.Size;

            m_MenuUI.ShowWindow(m_ShownFullScreen, m_ShownSize);
        }

        private void SetSliders()
        {
            m_MenuUI.SetMusicVolume(m_SettingsStore.MusicVolume);
            m_MenuUI.SetSfxVolume(m_SettingsStore.SfxVolume);
            m_MenuUI.SetBattleMessageSpeed(m_SettingsStore.BattleMessageSpeed);
            m_MenuUI.SetFieldMessageSpeed(m_SettingsStore.FieldMessageSpeed);
        }
    }
}

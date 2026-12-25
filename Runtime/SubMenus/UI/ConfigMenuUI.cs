using System;
using RPGFramework.Core.Display;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class ConfigMenuUI : MenuUI<IConfigMenuUI>, IConfigMenuUI
    {
        event Action<int> IConfigMenuUI.OnLanguageChanged
        {
            add => m_OnLanguageChanged += value;
            remove => m_OnLanguageChanged -= value;
        }

        event Action IConfigMenuUI.OnSliderStepped
        {
            add => m_OnSliderStepped += value;
            remove => m_OnSliderStepped -= value;
        }

        event Action<float> IConfigMenuUI.OnMusicVolumeChanged
        {
            add => m_OnMusicVolumeChanged += value;
            remove => m_OnMusicVolumeChanged -= value;
        }

        event Action<float> IConfigMenuUI.OnSfxVolumeChanged
        {
            add => m_OnSfxVolumeChanged += value;
            remove => m_OnSfxVolumeChanged -= value;
        }

        event Action<float> IConfigMenuUI.OnBattleMessageSpeedChanged
        {
            add => m_OnBattleMessageSpeedChanged += value;
            remove => m_OnBattleMessageSpeedChanged -= value;
        }

        event Action<float> IConfigMenuUI.OnFieldMessageSpeedChanged
        {
            add => m_OnFieldMessageSpeedChanged += value;
            remove => m_OnFieldMessageSpeedChanged -= value;
        }

        event Action IConfigMenuUI.OnFullScreenStepped
        {
            add => m_OnFullScreenStepped += value;
            remove => m_OnFullScreenStepped -= value;
        }

        event Action<int> IConfigMenuUI.OnResolutionStepped
        {
            add => m_OnResolutionStepped += value;
            remove => m_OnResolutionStepped -= value;
        }

        event Action<int> IConfigMenuUI.OnFrameRateStepped
        {
            add => m_OnFrameRateStepped += value;
            remove => m_OnFrameRateStepped -= value;
        }

        event Action<int> IConfigMenuUI.OnGraphicsStepped
        {
            add => m_OnGraphicsStepped += value;
            remove => m_OnGraphicsStepped -= value;
        }

        private const float SLIDER_INCREMENTAL_VALUE = 0.05f;

        private const string LANGUAGE_BUTTON             = "LanguageBtn";
        private const string MUSIC_VOLUME_BUTTON         = "MusicVolumeBtn";
        private const string MUSIC_VOLUME_SLIDER         = "MusicVolumeSlider";
        private const string SFX_VOLUME_BUTTON           = "SfxVolumeBtn";
        private const string SFX_VOLUME_SLIDER           = "SfxVolumeSlider";
        private const string BATTLE_MESSAGE_SPEED_BUTTON = "BattleMessageSpeedBtn";
        private const string BATTLE_MESSAGE_SPEED_SLIDER = "BattleMessageSpeedSlider";
        private const string FIELD_MESSAGE_SPEED_BUTTON  = "FieldMessageSpeedBtn";
        private const string FIELD_MESSAGE_SPEED_SLIDER  = "FieldMessageSpeedSlider";

        private event Action<int>   m_OnLanguageChanged;
        private event Action        m_OnSliderStepped;
        private event Action<float> m_OnMusicVolumeChanged;
        private event Action<float> m_OnSfxVolumeChanged;
        private event Action<float> m_OnBattleMessageSpeedChanged;
        private event Action<float> m_OnFieldMessageSpeedChanged;
        private event Action        m_OnFullScreenStepped;
        private event Action<int>   m_OnResolutionStepped;
        private event Action<int>   m_OnFrameRateStepped;
        private event Action<int>   m_OnGraphicsStepped;

        private readonly IDisplayService m_Display;

        // The rows are entries, as the cursor reaches only those.
        [LayoutElement(LANGUAGE_BUTTON)]
        private MenuEntry m_LanguageBtn;

        [LayoutElement(MUSIC_VOLUME_BUTTON)]
        private MenuEntry m_MusicVolumeBtn;

        [LayoutElement(MUSIC_VOLUME_SLIDER)]
        private Slider m_MusicVolumeSlider;

        [LayoutElement(SFX_VOLUME_BUTTON)]
        private MenuEntry m_SfxVolumeBtn;

        [LayoutElement(SFX_VOLUME_SLIDER)]
        private Slider m_SfxVolumeSlider;

        [LayoutElement(BATTLE_MESSAGE_SPEED_BUTTON)]
        private MenuEntry m_BattleMessageSpeedBtn;

        [LayoutElement(BATTLE_MESSAGE_SPEED_SLIDER)]
        private Slider m_BattleMessageSpeedSlider;

        [LayoutElement(FIELD_MESSAGE_SPEED_BUTTON)]
        private MenuEntry m_FieldMessageSpeedBtn;

        [LayoutElement(FIELD_MESSAGE_SPEED_SLIDER)]
        private Slider m_FieldMessageSpeedSlider;

        // Found by what they are, null for one the layout leaves out or the machine has no use for.
        private FullScreenEntry m_FullScreenEntry;
        private ResolutionEntry m_ResolutionEntry;
        private FrameRateEntry  m_FrameRateEntry;
        private GraphicsEntry   m_GraphicsEntry;

        // What they show, kept to be shown again in another language.
        private bool       m_IsFullScreen;
        private Vector2Int m_Size;
        private ushort     m_FrameRate;
        private string     m_GraphicsLevel;

        public ConfigMenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService, IMarkupService markupService, IDisplayService display)
            : base(uiProvider, localisationService, markupService)
        {
            m_Display         = display;
            m_FullScreenEntry = null;
            m_ResolutionEntry = null;
            m_FrameRateEntry  = null;
            m_GraphicsEntry   = null;
            m_IsFullScreen    = false;
            m_Size            = Vector2Int.zero;
            m_FrameRate       = FrameRates.VSYNC;
            m_GraphicsLevel   = null;
        }

        protected override void AddEntries()
        {
            GraphicsEntry graphics    = m_UIInstance.Q<GraphicsEntry>();
            bool          hasGraphics = graphics != null && DisplayChoices.LevelsOn(m_Display, graphics.Levels).Length > 1;

            m_FullScreenEntry = Keep(m_UIInstance.Q<FullScreenEntry>(), m_Display.HasWindow);
            m_ResolutionEntry = Keep(m_UIInstance.Q<ResolutionEntry>(), m_Display.HasWindow);
            m_FrameRateEntry  = Keep(m_UIInstance.Q<FrameRateEntry>(), m_Display.HasWindow);
            m_GraphicsEntry   = Keep(graphics, hasGraphics);
        }

        // The entry, or null once it is out of the layout.
        private static T Keep<T>(T entry, bool isOffered) where T : ValueEntry
        {
            if (isOffered)
            {
                return entry;
            }

            entry?.RemoveFromHierarchy();

            return null;
        }

        protected override string[] GetSheetNames()
        {
            ValueEntry[] entries = { m_FullScreenEntry, m_ResolutionEntry, m_FrameRateEntry, m_GraphicsEntry };
            string[]     names   = base.GetSheetNames();

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i] != null)
                {
                    names = JoinSheetNames(names, Array.ConvertAll(entries[i].ValueKeys, SheetOf));
                }
            }

            return names;
        }

        protected override void HookupUI()
        {
            m_LanguageBtn              = m_UIInstance.Q<MenuEntry>(LANGUAGE_BUTTON);
            m_MusicVolumeBtn           = m_UIInstance.Q<MenuEntry>(MUSIC_VOLUME_BUTTON);
            m_MusicVolumeSlider        = m_UIInstance.Q<Slider>(MUSIC_VOLUME_SLIDER);
            m_SfxVolumeBtn             = m_UIInstance.Q<MenuEntry>(SFX_VOLUME_BUTTON);
            m_SfxVolumeSlider          = m_UIInstance.Q<Slider>(SFX_VOLUME_SLIDER);
            m_BattleMessageSpeedBtn    = m_UIInstance.Q<MenuEntry>(BATTLE_MESSAGE_SPEED_BUTTON);
            m_BattleMessageSpeedSlider = m_UIInstance.Q<Slider>(BATTLE_MESSAGE_SPEED_SLIDER);
            m_FieldMessageSpeedBtn     = m_UIInstance.Q<MenuEntry>(FIELD_MESSAGE_SPEED_BUTTON);
            m_FieldMessageSpeedSlider  = m_UIInstance.Q<Slider>(FIELD_MESSAGE_SPEED_SLIDER);

            // Its row's button takes left and right for a slider; one taking focus on a click would leave the cursor
            // with no neighbours to move by.
            m_MusicVolumeSlider.focusable        = false;
            m_SfxVolumeSlider.focusable          = false;
            m_BattleMessageSpeedSlider.focusable = false;
            m_FieldMessageSpeedSlider.focusable  = false;

            m_LanguageBtn.RegisterCallback<NavigationMoveEvent>(OnLanguageBtnNavigate);
            m_MusicVolumeBtn.RegisterCallback<NavigationMoveEvent>(OnMusicVolumeBtnNavigate);
            m_SfxVolumeBtn.RegisterCallback<NavigationMoveEvent>(OnSfxVolumeBtnNavigate);
            m_BattleMessageSpeedBtn.RegisterCallback<NavigationMoveEvent>(OnBattleMessageSpeedBtnNavigate);
            m_FieldMessageSpeedBtn.RegisterCallback<NavigationMoveEvent>(OnFieldMessageSpeedBtnNavigate);

            m_MusicVolumeSlider.RegisterValueChangedCallback(OnMusicVolumeSliderChanged);
            m_SfxVolumeSlider.RegisterValueChangedCallback(OnSfxVolumeSliderChanged);
            m_BattleMessageSpeedSlider.RegisterValueChangedCallback(OnBattleMessageSpeedSliderChanged);
            m_FieldMessageSpeedSlider.RegisterValueChangedCallback(OnFieldMessageSpeedSliderChanged);

            HookupDisplay();
        }

        private void HookupDisplay()
        {
            if (m_FullScreenEntry != null)
            {
                m_FullScreenEntry.Stepped += _ => m_OnFullScreenStepped?.Invoke();
            }

            if (m_ResolutionEntry != null)
            {
                m_ResolutionEntry.Stepped += direction => m_OnResolutionStepped?.Invoke(direction);
            }

            if (m_FrameRateEntry != null)
            {
                m_FrameRateEntry.Stepped += direction => m_OnFrameRateStepped?.Invoke(direction);
            }

            if (m_GraphicsEntry != null)
            {
                m_GraphicsEntry.Stepped += direction => m_OnGraphicsStepped?.Invoke(direction);
            }
        }

        protected override void LocaliseUI()
        {
            ShowWindow();
            ShowFrameRate();
            ShowGraphicsLevel();
        }

        // A layout with Full Screen and no Resolution opens the largest of the usual windows.
        Vector2Int[] IConfigMenuUI.GetWindowSizes()
        {
            ResolutionEntry entry = m_ResolutionEntry ?? new ResolutionEntry();

            return entry.ToWindowSizes();
        }

        string[] IConfigMenuUI.GetFrameRates() => m_FrameRateEntry.Rates;

        string[] IConfigMenuUI.GetGraphicsLevels() => m_GraphicsEntry.Levels;

        void IConfigMenuUI.ShowWindow(bool isFullScreen, Vector2Int size)
        {
            m_IsFullScreen = isFullScreen;
            m_Size         = size;

            ShowWindow();
        }

        void IConfigMenuUI.ShowFrameRate(ushort rate)
        {
            m_FrameRate = rate;

            ShowFrameRate();
        }

        void IConfigMenuUI.ShowGraphicsLevel(string level)
        {
            m_GraphicsLevel = level;

            ShowGraphicsLevel();
        }

        private void ShowWindow()
        {
            if (m_FullScreenEntry != null)
            {
                string key = m_IsFullScreen ? m_FullScreenEntry.On : m_FullScreenEntry.Off;

                m_FullScreenEntry.ShowValue(m_LocalisationService.Get(key));
            }

            m_ResolutionEntry?.ShowValue(MenuFormat.Size(m_Size));
        }

        private void ShowFrameRate()
        {
            if (m_FrameRateEntry == null)
            {
                return;
            }

            string value = m_FrameRate == FrameRates.VSYNC     ? m_LocalisationService.Get(m_FrameRateEntry.VSync)
                         : m_FrameRate == FrameRates.UNLIMITED ? m_LocalisationService.Get(m_FrameRateEntry.Unlimited)
                                                               : MenuFormat.Number(m_FrameRate, m_LocalisationService);

            m_FrameRateEntry.ShowValue(value);
        }

        // Nothing for a level the entry does not name, whose text need not exist: a step goes to its first.
        private void ShowGraphicsLevel()
        {
            if (m_GraphicsEntry == null)
            {
                return;
            }

            bool   isNamed = Array.IndexOf(m_GraphicsEntry.Levels, m_GraphicsLevel) >= 0;
            string value   = isNamed ? m_LocalisationService.Get(m_GraphicsEntry.KeyOf(m_GraphicsLevel)) : string.Empty;

            m_GraphicsEntry.ShowValue(value);
        }

        void IConfigMenuUI.RefreshLocalisation()
        {
            Localise();
        }

        void IConfigMenuUI.SetMusicVolume(float volume)
        {
            m_MusicVolumeSlider.SetValueWithoutNotify(volume);
        }

        void IConfigMenuUI.SetSfxVolume(float volume)
        {
            m_SfxVolumeSlider.SetValueWithoutNotify(volume);
        }

        void IConfigMenuUI.SetBattleMessageSpeed(float speed)
        {
            m_BattleMessageSpeedSlider.SetValueWithoutNotify(speed);
        }

        void IConfigMenuUI.SetFieldMessageSpeed(float speed)
        {
            m_FieldMessageSpeedSlider.SetValueWithoutNotify(speed);
        }

        private void OnLanguageBtnNavigate(NavigationMoveEvent evt)
        {
            if (evt.direction == NavigationMoveEvent.Direction.Left)
            {
                m_OnLanguageChanged?.Invoke(-1);
                return;
            }

            if (evt.direction == NavigationMoveEvent.Direction.Right)
            {
                m_OnLanguageChanged?.Invoke(1);
            }
        }

        private void OnMusicVolumeBtnNavigate(NavigationMoveEvent evt)
        {
            OnSliderNavigate(m_MusicVolumeSlider, evt);
        }

        private void OnSfxVolumeBtnNavigate(NavigationMoveEvent evt)
        {
            OnSliderNavigate(m_SfxVolumeSlider, evt);
        }

        private void OnBattleMessageSpeedBtnNavigate(NavigationMoveEvent evt)
        {
            OnSliderNavigate(m_BattleMessageSpeedSlider, evt);
        }

        private void OnFieldMessageSpeedBtnNavigate(NavigationMoveEvent evt)
        {
            OnSliderNavigate(m_FieldMessageSpeedSlider, evt);
        }

        private void OnSliderNavigate(Slider slider, NavigationMoveEvent evt)
        {
            const float epsilon = 0.001f;
            float       value   = slider.value;

            if (evt.direction == NavigationMoveEvent.Direction.Left)
            {
                value = math.clamp(value - SLIDER_INCREMENTAL_VALUE, 0f, 1f);
            }
            else if (evt.direction == NavigationMoveEvent.Direction.Right)
            {
                value = math.clamp(value + SLIDER_INCREMENTAL_VALUE, 0f, 1f);
            }

            if (math.abs(slider.value - value) > epsilon)
            {
                m_OnSliderStepped?.Invoke();
                slider.value = value;
            }
        }

        private void OnMusicVolumeSliderChanged(ChangeEvent<float> evt)
        {
            m_OnMusicVolumeChanged?.Invoke(evt.newValue);
        }

        private void OnSfxVolumeSliderChanged(ChangeEvent<float> evt)
        {
            m_OnSfxVolumeChanged?.Invoke(evt.newValue);
        }

        private void OnBattleMessageSpeedSliderChanged(ChangeEvent<float> evt)
        {
            m_OnBattleMessageSpeedChanged?.Invoke(evt.newValue);
        }

        private void OnFieldMessageSpeedSliderChanged(ChangeEvent<float> evt)
        {
            m_OnFieldMessageSpeedChanged?.Invoke(evt.newValue);
        }
    }
}

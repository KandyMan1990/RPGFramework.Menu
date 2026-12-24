namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// The menu with no screen of its own that plays a tutorial through the menus it opens. While it is open the menu module
    /// gives none of them input: the presses they get are its own.
    /// </summary>
    internal interface ITutorialMenu : IMenu
    {
        /// <summary>A menu is about to open or close, or the module to be covered: nothing is pressed until they settle.</summary>
        void OnChanging();

        /// <summary>The change is over and the menus are on screen, the tutorial's to press on.</summary>
        void OnSettled(ITutorialStage stage);

#if UNITY_EDITOR
        /// <summary>
        /// Authoring only. The menu it opened has closed, or a menu tried to leave for another module, so it is over: an error
        /// where it had steps left.
        /// </summary>
        void OnMenusGone();
#endif
    }
}

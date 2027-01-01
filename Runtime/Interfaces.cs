using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Input;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Localisation;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Spoils;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu
{
    /// <summary>The UXML layout each menu's UI is built from, set by the game.</summary>
    public interface IMenuUIProvider
    {
        /// <summary>
        /// The layout of the menu named by <paramref name="menuId" />, the hash of its name: one of the framework's
        /// <c>MenuIds</c>, or a game's own.
        /// </summary>
        VisualTreeAsset GetLayout(ulong menuId);

        /// <summary>
        /// The layout of one slot in the Save and Load menus, each of its <see cref="ISaveSlotElement" />s showing
        /// something of the save.
        /// </summary>
        VisualTreeAsset SaveSlot { get; }

        /// <summary>
        /// The layout of one row of the Item menu, each of its <see cref="IItemSlotElement" />s showing something of the
        /// slot's item.
        /// </summary>
        VisualTreeAsset ItemSlot { get; }

        /// <summary>
        /// The layout of one row of the Magic menu, each of its <see cref="ISpellSlotElement" />s showing something of the
        /// place's spell.
        /// </summary>
        VisualTreeAsset MagicSlot { get; }

        /// <summary>
        /// The layout of one of a member's slots in the Equip menu, each of its <see cref="IEquipSlotElement" />s showing
        /// something of the slot and each <see cref="IEquipmentElement" /> something of what is worn in it.
        /// </summary>
        VisualTreeAsset EquipSlot { get; }

        /// <summary>
        /// The layout of one row of the Equip menu's list of what the member could wear, each of its
        /// <see cref="IEquipmentElement" />s showing something of the piece.
        /// </summary>
        VisualTreeAsset EquipmentSlot { get; }

        /// <summary>
        /// The layout of one row of the Shop menu's list, each of its <see cref="IShopWareElement" />s showing something of
        /// the goods.
        /// </summary>
        VisualTreeAsset ShopSlot { get; }

        /// <summary>
        /// The layout of one row of the Codex menu's list, each of its <see cref="ICodexSlotElement" />s showing something
        /// of the entry.
        /// </summary>
        VisualTreeAsset CodexSlot { get; }
    }

    /// <summary>
    /// An element of a save slot's layout that shows something of the save, filled as the slot is shown and again as
    /// the language changes. The framework's show a variable as a number, a play time or a text, a caption, the date
    /// and why a save cannot be loaded; a game's own implements this. The party is shown by
    /// <see cref="IPartyMemberElement" />s.
    /// </summary>
    public interface ISaveSlotElement
    {
        /// <summary>Shows <paramref name="preview" />, its text in <paramref name="localisation" />'s language.</summary>
        void Show(SavePreview preview, ILocalisationService localisation);
    }

    /// <summary>
    /// An element inside a <see cref="UI.PartyMember" /> that shows something of the member in its slot — a field of
    /// their record, their name, their portrait — in a save slot or a menu alike, from a save's values or the
    /// playthrough's. The framework's show a field as a number, the name and the portrait; a game's own, such as a bar
    /// of HP against its maximum, implements this.
    /// </summary>
    public interface IPartyMemberElement
    {
        /// <summary>
        /// Shows the member in roster record <paramref name="record" /> of <paramref name="values" />, defined by
        /// <paramref name="character" />, their text in <paramref name="localisation" />'s language: -1 and null for an
        /// empty slot, null for a character the game's database does not hold, and -1 with a character in name entry for
        /// one no record holds, such as a pet.
        /// </summary>
        void Show(SavePreview values, int record, CharacterDefinition character, ILocalisationService localisation);
    }

    /// <summary>
    /// An element of an item slot's layout that shows something of the item in the slot, filled as the slot is shown and
    /// again as the language changes. The framework's show the icon of the item's kind, its name and how many the party
    /// has; a game's own implements this.
    /// </summary>
    public interface IItemSlotElement
    {
        /// <summary>
        /// Shows <paramref name="count" /> of <paramref name="item" />, as <paramref name="items" /> defines it, its text
        /// in <paramref name="localisation" />'s language: null and 0 for an empty slot, and null for an item the database
        /// does not hold.
        /// </summary>
        void Show(ItemDefinition item, int count, IItemDatabase items, ILocalisationService localisation);
    }

    /// <summary>
    /// An element of a Magic menu row's layout that shows something of the spell in a place of a member's list, filled
    /// as the row is shown and again as the language changes. The framework's show the spell's name and the place's
    /// number; a game's own implements this.
    /// </summary>
    public interface ISpellSlotElement
    {
        /// <summary>
        /// Shows <paramref name="spell" /> and the number its place shows, what is left or what a cast costs, its text in
        /// <paramref name="localisation" />'s language: null for an empty place, or a spell the database does not hold.
        /// </summary>
        void Show(SpellDefinition spell, int number, ILocalisationService localisation);
    }

    /// <summary>
    /// An element of an Equip menu slot's layout that shows something of the slot, filled as the slot is shown and again
    /// as the language changes. The framework's shows the slot's name; a game's own implements this.
    /// </summary>
    public interface IEquipSlotElement
    {
        /// <summary>Shows <paramref name="slot" />, its text in <paramref name="localisation" />'s language.</summary>
        void Show(EquipSlotDefinition slot, ILocalisationService localisation);
    }

    /// <summary>
    /// An element of an Equip menu slot's layout, or of a row of its list, that shows something of a piece of equipment:
    /// what the slot holds, or what the row offers. The framework's show the icon of the piece's kind, its name and how
    /// many the party carries; a game's own implements this.
    /// </summary>
    public interface IEquipmentElement
    {
        /// <summary>
        /// Shows <paramref name="piece" />, as <paramref name="equipment" /> defines it, and <paramref name="count" />, how
        /// many the equipment inventory holds, its text in <paramref name="localisation" />'s language: null for nothing
        /// worn or a piece the database does not hold, and 0 for what a slot holds.
        /// </summary>
        void Show(EquipmentDefinition piece, int count, IEquipmentDatabase equipment, ILocalisationService localisation);
    }

    /// <summary>
    /// An element showing something of the goods its row holds: the framework's icon, name, price and count, or a game's own,
    /// in the shop slot's layout or a <see cref="UI.SpoilsGoodsRow" /> of the victory screens'.
    /// </summary>
    public interface IShopWareElement
    {
        /// <summary>Shows the goods of <paramref name="row" />, its text in <paramref name="localisation" />'s language.</summary>
        void Show(ShopRow row, ILocalisationService localisation);
    }

    /// <summary>
    /// An element showing something of a codex entry, filled as it is shown and again as the language changes: in the
    /// codex slot's layout, of the entry its row holds; in the Codex menu's, outside its list, of the entry the cursor is
    /// on or that is read, its page. The framework's show its title, its picture, its state's name, its number and its
    /// text; a game's own implements this, as a bestiary's turning model would.
    /// </summary>
    public interface ICodexSlotElement
    {
        /// <summary>
        /// Shows the entry <paramref name="row" /> holds, as <paramref name="codex" /> defines it, its text in
        /// <paramref name="localisation" />'s language.
        /// </summary>
        void Show(CodexRow row, ICodexDatabase codex, ILocalisationService localisation);

        /// <summary>
        /// Shows a place whose entry is not yet known, <paramref name="number" /> in its category counting from 1, its
        /// text in <paramref name="localisation" />'s language: nothing of the entry.
        /// </summary>
        void ShowLocked(int number, ILocalisationService localisation);
    }

    /// <summary>
    /// Each menu's id, the hash of its name, to the interface the menu is bound to, for the menu module to resolve:
    /// the framework's menus, and a game's own added through <see cref="IMenuDatabaseBuilder" /> in its menu scene's
    /// installer. Fixed once bound: what reads it cannot add to it.
    /// </summary>
    public interface IMenuDatabase
    {
        /// <summary>The interface the menu with this id is bound to, such as <see cref="IPartyMenu" />.</summary>
        Type GetMenuType(ulong menuId);
    }

    /// <summary>
    /// A <see cref="MenuDatabase" /> as a game's menu scene installer adds its own menus to it, before binding it as
    /// <see cref="IMenuDatabase" />.
    /// </summary>
    public interface IMenuDatabaseBuilder
    {
        /// <summary>
        /// Adds a game's own menu, opened as <paramref name="menuId" />, the hash of its name, and resolved as
        /// <typeparamref name="TMenu" />, the interface the game binds it to. A framework menu is replaced by binding its
        /// interface to the game's own class, not here.
        /// </summary>
        void Add<TMenu>(ulong menuId) where TMenu : IMenu;
    }

    /// <summary>
    /// One menu screen's behaviour, on the menu module's stack: entered, suspended under the next, resumed as that one
    /// closes, and exited. Its <see cref="IMenuUI" /> is what it shows.
    /// </summary>
    public interface IMenu
    {
        /// <summary>
        /// Whether the menu under this one hides while this one is open, rather than showing beneath it.
        /// </summary>
        bool HidePreviousUIOnSuspend { get; }

        /// <summary>
        /// Builds the menu's UI in <paramref name="parent" />, from the layout the UI provider holds for
        /// <paramref name="menuId" />, without taking input yet.
        /// </summary>
        Task OnEnterAsync(VisualElement parent, ulong menuId, Dictionary<string, object> args = null); //TODO: args should probably be more strongly typed than a dictionary

        /// <summary>Another menu opens over this one: it hides its UI when asked to.</summary>
        Task OnSuspendAsync(bool hideUI);

        /// <summary>The menu over this one has closed: its UI shows again.</summary>
        Task OnResumeAsync();

        /// <summary>The menu closes for good, its UI removed.</summary>
        Task OnExitAsync();

        /// <summary>
        /// Starts or stops the menu and its UI reacting to the player. The menu module turns it on once a change has
        /// faded in and off as the next begins, so nothing pressed while the screen fades does anything.
        /// </summary>
        void SetInputEnabled(bool enabled);
    }

    /// <summary>
    /// What a menu shows: built from the provider's layout, localised, and reporting the player's presses to its
    /// <see cref="IMenu" />.
    /// </summary>
    public interface IMenuUI
    {
        /// <summary>Raised when the player presses back in the UI.</summary>
        event Action OnBackButtonPressed;

        /// <summary>Raised when the player moves the cursor to another button, for the menu to sound.</summary>
        event Action OnCursorMoved;

        /// <summary>
        /// Raised as the UI has found its layout's entries, before the cursor is put on one, for the menu to grey those it
        /// does not offer, and act on anything else they name.
        /// </summary>
        event Action OnEntriesFound;

        /// <summary>Raised with an entry's place among <see cref="Entries" /> as the player chooses it, offered or not.</summary>
        event Action<int> OnEntryChosen;

        /// <summary>
        /// Raised with the roster record of the party member the player chooses, while a choice of members is open
        /// (<see cref="ChooseMembers" />).
        /// </summary>
        event Action<int> OnMemberChosen;

        /// <summary>Raised as the player presses Confirm on the notice shown, or clicks it.</summary>
        event Action OnNoticeConfirmed;

        /// <summary>Raised as the notice shown has waited as long as its layout says.</summary>
        event Action OnNoticeTimedOut;

        /// <summary>What each of the layout's entries does, in the layout's order, once the UI has entered.</summary>
        IReadOnlyList<MenuChoice> Entries { get; }

        /// <summary>Greys an entry out, or shows it offered again; greyed, it stays on the cursor's path.</summary>
        void SetEntryGreyed(int entry, bool greyed);

        /// <summary>Whether any of the layout's party members shows someone, who could be chosen.</summary>
        bool ShowsAMember { get; }

        /// <summary>
        /// Moves the cursor from the element it is on to the layout's party members who show someone, who alone take it
        /// until the choice ends: for the player to choose one, the cursor starting on the member showing
        /// <paramref name="startRecord" /> or else the first; or, with <paramref name="all" />, every one of them at once,
        /// each marked as targeted and the cursor still on the first. At least one must show someone
        /// (<see cref="ShowsAMember" />).
        /// </summary>
        void ChooseMembers(bool all, int startRecord);

        /// <summary>
        /// As <see cref="ChooseMembers" /> for one member, the cursor starting on the first, of those showing the party's own
        /// slots alone: a member shown as joined or of the reserve does not take it. At least one slot must show someone.
        /// </summary>
        void ChooseFromParty();

        /// <summary>The roster records of the layout's party members who show someone, in the layout's order.</summary>
        int[] GetShownRecords();

        /// <summary>
        /// Ends a choice of party members, the cursor back on the element it was opened from: at once, or, while the UI is
        /// suspended under the menu a member was chosen for, as it shows again.
        /// </summary>
        void EndMemberChoice();

        /// <summary>
        /// Shows a text in the layout's <see cref="UI.MenuNotice" />, which holds the cursor until it is hidden, one at a
        /// time.
        /// </summary>
        /// <param name="text">The hash of the text's key, in a sheet the menu has loaded.</param>
        /// <param name="record">
        /// The roster record of the member it is about, whom <c>{Name}</c> names as their
        /// <see cref="UI.PartyMemberName" /> in the layout does; -1 for no one.
        /// </param>
        /// <param name="firstAmount">The number <c>{Amount}</c> shows.</param>
        /// <param name="secondAmount">The number <c>{Amount 2}</c> shows.</param>
        void ShowNotice(ulong text, int record, long firstAmount, long secondAmount);

        /// <summary>Hides the notice shown, the cursor back on the element it was on.</summary>
        void HideNotice();

        /// <summary>
        /// The next press on the shortest way from where the cursor is to what is named <paramref name="name" />: an entry by
        /// its <c>name</c> in the layout, or without one the menu it opens or its command; a party member by the character;
        /// and a row by the item, spell, piece, ware, codex entry, equipment slot or letter it shows. None where the cursor is
        /// there already, and false where no presses lead there.
        /// </summary>
        bool TryFindStep(ulong name, out NavigationMoveEvent.Direction direction);

        /// <summary>The element focused when the menu opens.</summary>
        VisualElement GetDefaultFocusedElement();

        /// <summary>The element focused when the menu was last suspended, for focus to return to.</summary>
        VisualElement GetLastFocusedElement();

        /// <summary>
        /// Builds the UI in <paramref name="parent" /> from the layout the UI provider holds for
        /// <paramref name="menuId" />, localises it, focuses its default element and shows it.
        /// </summary>
        Task OnEnterAsync(VisualElement parent, ulong menuId, Dictionary<string, object> args = null); //TODO: args should probably be more strongly typed than a dictionary

        /// <summary>Remembers the focused element, hiding the UI when <paramref name="hideUI" />.</summary>
        Task OnSuspendAsync(bool hideUI);

        /// <summary>Shows the UI again, with focus back where it was.</summary>
        Task OnResumeAsync();

        /// <summary>Removes the UI.</summary>
        Task OnExitAsync();

        /// <summary>Starts or stops the UI reacting to presses, as its menu says.</summary>
        void SetInputEnabled(bool enabled);
    }

    /// <summary>
    /// The Language menu: choosing the language the game is shown in, on first launch and from Config.
    /// </summary>
    [MenuName(MenuIds.LANGUAGE)]
    public interface ILanguageMenu : IMenu
    {
    }

    /// <summary>The title menu: its entries, New Game, Load Game, Settings and Quit in the sample, and the game's version.</summary>
    [MenuName(MenuIds.BEGIN)]
    public interface IBeginMenu : IMenu
    {
        /// <summary>Begins a new game in the module the game's router names for a playthrough.</summary>
        [MenuCommand]
        void NewGame();

        /// <summary>Plays the cancel sound out and quits.</summary>
        [MenuCommand]
        void Quit();
    }
#if ENABLE_RPG_FRAMEWORK_DEBUG

    /// <summary>The title's entry for the debug room, added in code, so never offered in the UI Builder.</summary>
    internal interface IDebugBeginMenu
    {
        /// <summary>Begins a playthrough in the debug room.</summary>
        [MenuCommand]
        void DebugRoom();
    }
#endif

    /// <summary>The Config menu: language, volumes and message speeds, saved to the player's settings.</summary>
    [MenuName(MenuIds.CONFIG)]
    public interface IConfigMenu : IMenu
    {
    }

    /// <summary>
    /// The party menu opened from the field: where the player is, the play time, the party and its order, and the menus its
    /// layout opens.
    /// </summary>
    [MenuName(MenuIds.PARTY)]
    public interface IPartyMenu : IMenu
    {
        /// <summary>Has the player choose two of the party in turn to change places, until they cancel.</summary>
        [MenuCommand]
        void Order();
    }

    /// <summary>The Save menu: a new save or one written over, from the party menu where saving is allowed.</summary>
    [MenuName(MenuIds.SAVE)]
    public interface ISaveMenu : IMenu
    {
    }

    /// <summary>The Load menu: the saves to begin a playthrough from, from the title.</summary>
    [MenuName(MenuIds.LOAD)]
    public interface ILoadMenu : IMenu
    {
    }

    /// <summary>
    /// The victory screens: what a battle gave, a page at a time as the layout holds them, its points and money given as they
    /// count and its goods as the screens open. The router opens it, on what the battle left in <c>IBattleSpoilsStore</c>.
    /// </summary>
    [MenuName(MenuIds.SPOILS)]
    public interface ISpoilsMenu : IMenu
    {
    }

    /// <summary>
    /// The Status menu: one party member's values, on one screen the game lays out, moving to the previous or next
    /// member.
    /// </summary>
    [MenuName(MenuIds.STATUS)]
    public interface IStatusMenu : IMenu
    {
    }

    /// <summary>
    /// Party select: who is in the party, from everyone who has joined, two places chosen in turn changing places, a
    /// locked member staying where they are, and the party written as the player leaves. Opened on a number, it shows that
    /// many parties, from the first, and the one reserve they share.
    /// </summary>
    [MenuName(MenuIds.PARTY_SELECT, MenuArgumentType.PartyCount)]
    public interface IPartySelectMenu : IMenu
    {
    }

    /// <summary>
    /// The Item menu: the party's items, a row a slot in pages, used, rearranged and sorted by the commands its layout
    /// holds.
    /// </summary>
    [MenuName(MenuIds.ITEM)]
    public interface IItemMenu : IMenu
    {
        /// <summary>Lists what the entry names, an item used as its row is chosen.</summary>
        /// <param name="entry">The entry's place among the menu UI's entries.</param>
        [MenuCommand]
        void Use(int entry);

        /// <summary>Lists what the entry names, two rows chosen in turn swapping.</summary>
        /// <param name="entry">The entry's place among the menu UI's entries.</param>
        [MenuCommand]
        void Rearrange(int entry);

        /// <summary>Sorts the inventory in the game's order.</summary>
        [MenuCommand]
        void Sort();
    }

    /// <summary>
    /// The Magic menu: a party member's spells, a row a place of their list in pages, each cast on whom it targets,
    /// moving to the previous or next member.
    /// </summary>
    [MenuName(MenuIds.MAGIC)]
    public interface IMagicMenu : IMenu
    {
    }

    /// <summary>
    /// The Codex menu: the codex's entries by category — a journal, a quest log, a bestiary — each of its layout's
    /// <see cref="UI.CodexMenuEntry" />s listing one, in pages. Its menu's argument
    /// (<see cref="SharedTypes.MenuArgs.Argument" />) may name an entry, which is made known and shown on its own, or the
    /// category to list first.
    /// </summary>
    [MenuName(MenuIds.CODEX, MenuArgumentType.CodexEntry)]
    public interface ICodexMenu : IMenu
    {
        /// <summary>Lists the category the entry names, the cursor moving to its first row.</summary>
        /// <param name="entry">The entry's place among the menu UI's entries.</param>
        [MenuCommand]
        void List(int entry);
    }

    /// <summary>
    /// The Equip menu: what a party member wears, a row a slot, each changed from a list of what they could wear there,
    /// moving to the previous or next member. <see cref="IEquipService" /> holds its rules.
    /// </summary>
    [MenuName(MenuIds.EQUIP)]
    public interface IEquipMenu : IMenu
    {
        /// <summary>Asks whether to take off everything that may come off, and does so on yes.</summary>
        [MenuCommand]
        void RemoveAll();

        /// <summary>Dresses the member in what the game's <see cref="IEquipmentOptimiser" /> finds best.</summary>
        [MenuCommand]
        void Optimise();
    }

    /// <summary>
    /// The Shop menu: the shop its menu's argument names (<see cref="SharedTypes.MenuArgs.Argument" />), what it sells and
    /// what the party carries a row each in pages, each traded for the party's money. <see cref="IShopService" /> holds its
    /// rules.
    /// </summary>
    [MenuName(MenuIds.SHOP, MenuArgumentType.Shop)]
    public interface IShopMenu : IMenu
    {
        /// <summary>Lists what the shop sells now, for the party to buy.</summary>
        /// <param name="entry">The entry's place among the menu UI's entries.</param>
        [MenuCommand]
        void Buy(int entry);

        /// <summary>Lists everything the party carries, for it to sell what the shop takes.</summary>
        /// <param name="entry">The entry's place among the menu UI's entries.</param>
        [MenuCommand]
        void Sell(int entry);

        /// <summary>Leaves the shop, as Cancel does.</summary>
        [MenuCommand]
        void Leave();
    }

    /// <summary>
    /// Name entry: the player names the character its menu's argument names (<see cref="SharedTypes.MenuArgs.Argument" />),
    /// letter by letter or in a text field, starting from their own name. Cancel takes the last letter off, and only
    /// <see cref="Confirm" /> leaves, so what opened it can rely on the name being settled.
    /// </summary>
    [MenuName(MenuIds.NAME_ENTRY, MenuArgumentType.Character)]
    public interface INameEntryMenu : IMenu
    {
        /// <summary>Shows the letters of the entry chosen, a <see cref="UI.LetterPage" />.</summary>
        /// <param name="entry">The entry's place among the menu UI's entries.</param>
        [MenuCommand]
        void ShowPage(int entry);

        /// <summary>
        /// Opens a text field holding the name so far, for a keyboard, an IME or an on-screen keyboard; an entry naming it is
        /// greyed where there is neither keyboard.
        /// </summary>
        [MenuCommand]
        void Type();

        /// <summary>Adds a space.</summary>
        [MenuCommand]
        void Space();

        /// <summary>Takes the last letter off.</summary>
        [MenuCommand]
        void Delete();

        /// <summary>Puts the character's own name back.</summary>
        [MenuCommand]
        void Default();

        /// <summary>Keeps the name and leaves, unless it is empty or blank.</summary>
        [MenuCommand]
        void Confirm();
    }

    /// <summary>The Language menu's UI.</summary>
    public interface ILanguageMenuUI : IMenuUI
    {
        /// <summary>Raised with -1 or 1 as the player steps to the previous or next language.</summary>
        event Action<int> OnLanguageChanged;

        /// <summary>Shows every label again in the language now chosen.</summary>
        void RefreshLocalisation();
    }

    /// <summary>The title menu's UI: its entries are its layout's, beside the game's version.</summary>
    public interface IBeginMenuUI : IMenuUI
    {
    }

    /// <summary>The Config menu's UI.</summary>
    public interface IConfigMenuUI : IMenuUI
    {
        /// <summary>Raised with -1 or 1 as the player steps to the previous or next language.</summary>
        event Action<int> OnLanguageChanged;

        /// <summary>
        /// Raised as the player steps a slider by a direction, before its value changes; dragging it with the pointer
        /// raises only the value.
        /// </summary>
        event Action OnSliderStepped;

        /// <summary>Raised with the music volume, 0 to 1, as the player moves its slider.</summary>
        event Action<float> OnMusicVolumeChanged;

        /// <summary>Raised with the sound effects' volume, 0 to 1, as the player moves its slider.</summary>
        event Action<float> OnSfxVolumeChanged;

        /// <summary>Raised with the battle message speed, 0 to 1, as the player moves its slider.</summary>
        event Action<float> OnBattleMessageSpeedChanged;

        /// <summary>Raised with the field message speed, 0 to 1, as the player moves its slider.</summary>
        event Action<float> OnFieldMessageSpeedChanged;

        /// <summary>Raised as the player steps Full Screen, either way being the other of its two.</summary>
        event Action OnFullScreenStepped;

        /// <summary>Raised with -1 or 1 as the player steps to a smaller or a larger size.</summary>
        event Action<int> OnResolutionStepped;

        /// <summary>Raised with -1 or 1 as the player steps to a lower or a higher frame rate.</summary>
        event Action<int> OnFrameRateStepped;

        /// <summary>Raised with -1 or 1 as the player steps to the quality level before or after.</summary>
        event Action<int> OnGraphicsStepped;

        /// <summary>The sizes of window the menu offers, in any order and at least one, which need not fit the display.</summary>
        Vector2Int[] GetWindowSizes();

        /// <summary>
        /// The frame rates the menu offers, as a <see cref="UI.FrameRateEntry.Rates" /> names them, which need not suit the
        /// display.
        /// </summary>
        string[] GetFrameRates();

        /// <summary>The quality levels the menu offers, by name, some of which the platform may not have.</summary>
        string[] GetGraphicsLevels();

        /// <summary>Shows whether the game fills the screen, and its size.</summary>
        void ShowWindow(bool isFullScreen, Vector2Int size);

        /// <summary>
        /// Shows the most frames a second, which <see cref="Core.Display.FrameRates" /> names where it is not a number of them.
        /// </summary>
        void ShowFrameRate(ushort rate);

        /// <summary>Shows the quality level named <paramref name="level" />.</summary>
        void ShowGraphicsLevel(string level);

        /// <summary>Shows every label again in the language now chosen.</summary>
        void RefreshLocalisation();

        /// <summary>Puts the music volume slider at a value, 0 to 1, without raising its event.</summary>
        void SetMusicVolume(float volume);

        /// <summary>Puts the sound effects' volume slider at a value, 0 to 1, without raising its event.</summary>
        void SetSfxVolume(float volume);

        /// <summary>Puts the battle message speed slider at a value, 0 to 1, without raising its event.</summary>
        void SetBattleMessageSpeed(float speed);

        /// <summary>Puts the field message speed slider at a value, 0 to 1, without raising its event.</summary>
        void SetFieldMessageSpeed(float speed);
    }

    /// <summary>The party menu's UI: its entries are the layout's, and beside them where the player is and the clock.</summary>
    public interface IPartyMenuUI : IMenuUI
    {
        /// <summary>Shows where the player is, by the place's localisation key hash.</summary>
        void SetLocationName(ulong keyHash);

        /// <summary>Shows the play time as hours and minutes, the colon lit or not as it blinks.</summary>
        void SetPlayTime(uint seconds, bool colonLit);

        /// <summary>
        /// Shows the countdown as minutes and seconds in the play time's place, while it is on screen, the colon lit or
        /// not as it blinks.
        /// </summary>
        void SetCountdown(uint seconds, bool colonLit);

        /// <summary>Shows the party, each of the layout's <see cref="UI.PartyMember" />s its slot of the playthrough.</summary>
        void ShowParty(SavePreview playthrough);

        /// <summary>Marks the member shown for a party slot as picked to change places, and no other; -1 for none.</summary>
        void MarkSlot(int slot);
    }

    /// <summary>The Status menu's UI: the member it shows, in its layout's <see cref="UI.ChosenMember" />.</summary>
    public interface IStatusMenuUI : IMenuUI
    {
        /// <summary>
        /// Whether the menu moves on past the party to the characters who have joined outside it, as the layout's member
        /// says.
        /// </summary>
        bool IncludesReserve { get; }

        /// <summary>Shows the member in roster record <paramref name="record" /> of the playthrough; -1 for none.</summary>
        void ShowMember(SavePreview playthrough, int record);
    }

    /// <summary>
    /// The victory screens' UI: its layout's <see cref="UI.SpoilsPage" />s, one shown at a time, each showing whatever of the
    /// battle's points, money and goods its elements name.
    /// </summary>
    public interface ISpoilsMenuUI : IMenuUI
    {
        /// <summary>Raised as the player presses Confirm, or clicks the page.</summary>
        event Action OnPressed;

        /// <summary>How many pages the layout holds.</summary>
        int PageCount { get; }

        /// <summary>The sheets the goods' text and the game's own are in, by their names' hashes, loaded with the layout's; set before the UI enters.</summary>
        void SetSheets(ulong[] sheets);

        /// <summary>Shows the members as the playthrough has them before anything is counted, and what is to count.</summary>
        void ShowBefore(SavePreview playthrough, ISpoilsTally tally);

        /// <summary>Shows the members as the playthrough has them now, and what is left to count.</summary>
        void ShowNow(SavePreview playthrough);

        /// <summary>
        /// Whether a page shows points of a kind still to count, for the member in a roster record or, at -1, for the party;
        /// asked once the members are shown.
        /// </summary>
        bool ShowsPoints(int page, ulong points, int record);

        /// <summary>Whether a page shows the money still to count.</summary>
        bool ShowsMoney(int page);

        /// <summary>How many goods a page lists at once; 0 for one that lists none.</summary>
        int GetRows(int page);

        /// <summary>Whether a page is passed over where nothing it shows was won.</summary>
        bool IsSkippedWhenEmpty(int page);

        /// <summary>
        /// Shows a page and no other, listing the goods from <paramref name="first" /> on in as many rows as it has, and saying
        /// so where nothing on it was won.
        /// </summary>
        void ShowPage(int page, IReadOnlyList<SpoilsRow> goods, int first, bool empty);
    }

    /// <summary>
    /// Party select's UI: a <see cref="UI.PartyMember" /> in its layout for each slot of each party it can show and for each
    /// place of the reserve, each showing whoever the menu puts there. A place is numbered the slots of each party shown
    /// first, then the reserve's places.
    /// </summary>
    public interface IPartySelectMenuUI : IMenuUI
    {
        /// <summary>Raised with a place as the player chooses it.</summary>
        event Action<int> OnPlaceChosen;

        /// <summary>How many places of the reserve the layout has.</summary>
        int ReservePlaces { get; }

#if UNITY_EDITOR
        /// <summary>How many parties the layout can show.</summary>
        int Parties { get; }
#endif

        /// <summary>
        /// Shows the layout's first <paramref name="parties" /> parties and hides the rest, its root classed
        /// <c>rpg-parties-2</c> for two. Called as the menu enters, before the places are shown.
        /// </summary>
        void ShowParties(int parties);

        /// <summary>
        /// Shows the playthrough's members at the places <paramref name="records" /> gives them, -1 for an empty place, and
        /// <paramref name="picked" /> marked, -1 for none.
        /// </summary>
        void ShowPlaces(SavePreview playthrough, int[] records, int picked);
    }

    /// <summary>
    /// Name entry's UI: the character, their name so far in its <see cref="UI.NamePlaces" />, and the letters of one
    /// <see cref="UI.LetterPage" /> at a time beside the entries, or the text field a name is typed in. Its first page
    /// shows as it enters.
    /// </summary>
    public interface INameEntryMenuUI : IMenuUI
    {
        /// <summary>Raised with a letter as the player chooses it.</summary>
        event Action<string> OnLetterChosen;

        /// <summary>Raised with what the player typed in the text field, as it closes.</summary>
        event Action<string> OnNameTyped;

        /// <summary>Raised as the text field closes with what the player typed left, the name to stay as it was.</summary>
        event Action OnTypingPutBack;

        /// <summary>Whether there is a keyboard to type with, of the player's or on the screen.</summary>
        bool CanType { get; }

        /// <summary>The character's own name in the player's language, once the UI has entered.</summary>
        string DefaultName { get; }

        /// <summary>The most letters a name has, as the layout's <see cref="UI.NamePlaces" /> says.</summary>
        int LongestName { get; }

        /// <summary>
        /// The pages the player's language has letters for, in the layout's order, each its entry's place among
        /// <see cref="IMenuUI.Entries" />.
        /// </summary>
        IReadOnlyList<int> Pages { get; }

        /// <summary>
        /// Who is being named, in roster record <paramref name="record" /> of the playthrough, -1 for one no record holds;
        /// set before the UI enters.
        /// </summary>
        void SetCharacter(SavePreview playthrough, int record, CharacterDefinition character);

        /// <summary>Shows the name so far, a letter each.</summary>
        void ShowName(string[] letters);

        /// <summary>
        /// Opens the text field on the name so far, which takes every press until it closes itself, the cursor back where it
        /// was.
        /// </summary>
        void OpenField(string name);

        /// <summary>
        /// Shows the letters of one of <see cref="Pages" />, a cursor among them keeping its place, or the nearest letter
        /// to it.
        /// </summary>
        void ShowPage(int entry);

        /// <summary>Moves the cursor to the entry that confirms the name.</summary>
        void FocusConfirm();
    }

    /// <summary>
    /// The Item menu's UI: its commands are its layout's entries, beside a row for each slot of the inventory, laid out
    /// as <see cref="IMenuUIProvider.ItemSlot" />, in pages of as many rows as its list shows.
    /// </summary>
    public interface IItemMenuUI : IMenuUI
    {
        /// <summary>Raised with a slot's place as the player chooses its row.</summary>
        event Action<int> OnSlotChosen;

        /// <summary>The slot whose row the cursor is on; -1 while it is on anything else.</summary>
        int FocusedSlot { get; }

        /// <summary>
        /// Which items each entry lists, in the order of <see cref="IMenuUI.Entries" />: the kinds an
        /// <see cref="UI.ItemMenuEntry" /> names, every slot for any other entry. Found with the entries.
        /// </summary>
        IReadOnlyList<ItemListKinds> Lists { get; }

        /// <summary>
        /// The inventory the rows show and the database defining its items; set before the UI enters.
        /// </summary>
        void SetItems(IInventoryStore inventory, IItemDatabase items);

        /// <summary>
        /// Lists the slots <paramref name="listed" /> marks, a slot to a row in the inventory's order, as the inventory
        /// holds them now, greying each item <paramref name="usable" /> does not mark, both by slot. It shows the page the
        /// cursor is on, or the row a member is being chosen from, or else the first. Until it is called, every slot is
        /// listed.
        /// </summary>
        void ShowSlots(bool[] listed, bool[] usable);

        /// <summary>Shows the party, each of the layout's <see cref="UI.PartyMember" />s its slot of the playthrough.</summary>
        void ShowParty(SavePreview playthrough);

        /// <summary>Marks a slot as the one rearranging moves, or clears its mark.</summary>
        void SetSlotMarked(int slot, bool marked);

        /// <summary>Moves the cursor to a listed slot's row.</summary>
        void FocusSlot(int slot);

        /// <summary>Moves the cursor to an entry, by its place among <see cref="IMenuUI.Entries" />.</summary>
        void FocusEntry(int entry);
    }

    /// <summary>
    /// The Magic menu's UI: the member whose spells it lists, in its layout's <see cref="UI.ChosenMember" />, and a row for
    /// each place of their list, laid out as <see cref="IMenuUIProvider.MagicSlot" />, in pages of as many rows as its
    /// list shows.
    /// </summary>
    public interface IMagicMenuUI : IMenuUI
    {
        /// <summary>Raised with a place of the member's list as the player chooses its row.</summary>
        event Action<int> OnPlaceChosen;

        /// <summary>The place whose row the cursor is on; -1 while it is on anything else.</summary>
        int FocusedPlace { get; }

        /// <summary>
        /// Whether the menu moves on past the party to the characters who have joined outside it, as the layout's member
        /// says.
        /// </summary>
        bool IncludesReserve { get; }

        /// <summary>
        /// The lists the rows show, the database defining their spells, and how many rows there are, the most places any
        /// member has; set before the UI enters.
        /// </summary>
        void SetSpells(ISpellProvider spells, ISpellDatabase database, int rows);

        /// <summary>
        /// Shows the member in roster record <paramref name="record" />, -1 for none, and lists their places as the
        /// provider holds them now, greying each spell <paramref name="castable" /> does not mark, by place. It shows the
        /// page the cursor is on, or else the first; a cursor on a row no longer listed leaves it.
        /// </summary>
        void ShowMember(int record, bool[] castable);

        /// <summary>
        /// Shows the party: the member and each of the layout's <see cref="UI.PartyMember" />s, from the playthrough.
        /// </summary>
        void ShowParty(SavePreview playthrough);

        /// <summary>Moves the cursor to a listed place's row.</summary>
        void FocusPlace(int place);
    }

    /// <summary>
    /// The Codex menu's UI: its entries, each listing a category, linked as a row, and a row for each entry of the longest
    /// category, laid out as <see cref="IMenuUIProvider.CodexSlot" />, in pages of as many rows as its list shows.
    /// </summary>
    public interface ICodexMenuUI : IMenuUI
    {
        /// <summary>Raised as the UI first shows, the cursor on its first entry, before a frame of it is drawn.</summary>
        event Action OnShown;

        /// <summary>Raised with a row's place in the list as the player chooses it.</summary>
        event Action<int> OnRowChosen;

        /// <summary>Raised as the player turns the page being read, -1 to the entry before and 1 to the one after.</summary>
        event Action<int> OnPageTurned;

        /// <summary>
        /// Raised as the player follows the link chosen on the page being read, with the name hash of the entry it leads to.
        /// </summary>
        event Action<ulong> OnLinkFollowed;

        /// <summary>
        /// Raised as the player chooses the line on the page being read that plays its entry's tutorial, with that one's name
        /// hash. The page is read again from where it was as the menu shows again.
        /// </summary>
        event Action<ulong> OnTutorialChosen;

        /// <summary>Raised as the player confirms at the end of a page shown on its own, with no link chosen.</summary>
        event Action OnPageFinished;

        /// <summary>The row the cursor is on; -1 while it is on anything else.</summary>
        int FocusedRow { get; }

        /// <summary>
        /// The hash of the name of the category an entry lists, by its place among <see cref="IMenuUI.Entries" />; 0 for
        /// one that is no <see cref="UI.CodexMenuEntry" />, or names none. Found with the entries.
        /// </summary>
        ulong GetCategory(int entry);

        /// <summary>
        /// Whether an entry lists every entry of its category in its place, those not yet known locked, rather than only
        /// those known.
        /// </summary>
        bool ShowsLocked(int entry);

        /// <summary>
        /// The codex the rows show, and how many rows there are, the most entries any category has; set before the UI
        /// enters.
        /// </summary>
        void SetCodex(ICodexDatabase codex, int rows);

        /// <summary>
        /// Lists the first <paramref name="count" /> of <paramref name="rows" />, the category of the entry at
        /// <paramref name="entry" />, whose help the rows show, with <paramref name="found" />, how many of its entries are
        /// known, of <paramref name="total" />. It shows the page of the list <paramref name="row" /> is on, and that row's
        /// entry; a cursor on a row no longer listed leaves it.
        /// </summary>
        void ShowRows(int entry, CodexRow[] rows, int count, int found, int total, int row);

        /// <summary>
        /// Marks what has not been read since it was found or moved on, with the class <c>rpg-codex-unread</c>: each row of
        /// the list, and each entry whose category holds any, by its place among <see cref="IMenuUI.Entries" />.
        /// </summary>
        void ShowUnread(bool[] rows, bool[] entries);

        /// <summary>Moves the cursor to a listed row.</summary>
        void FocusRow(int row);

        /// <summary>Moves the cursor to an entry, by its place among <see cref="IMenuUI.Entries" />.</summary>
        void FocusEntry(int entry);

        /// <summary>Whether its layout has a <see cref="UI.CodexText" /> outside its list, which takes the cursor to read.</summary>
        bool CanRead { get; }

        /// <summary>Whether the cursor is on the page, reading.</summary>
        bool Reading { get; }

        /// <summary>Where the page is being read, for the menu to come back to.</summary>
        CodexPlace Place { get; }

        /// <summary>
        /// Shows a listed row's entry on the page, at a place in it, and moves the cursor to its
        /// <see cref="UI.CodexText" />, the root classed <c>rpg-codex-reading</c> until the cursor leaves it.
        /// </summary>
        void Read(int row, CodexPlace place);

        /// <summary>
        /// As <see cref="Read" />, for an entry shown on its own, opened by its name or of a category the layout does not
        /// list: the root is classed <c>rpg-codex-alone</c> too, for a layout to hide its categories and list. With no link
        /// chosen, a submit scrolls the page on, and at its end raises <see cref="OnPageFinished" />.
        /// </summary>
        void ReadAlone(CodexRow page, CodexPlace place);
    }

    /// <summary>
    /// The Equip menu's UI: the member it dresses, in its layout's <see cref="UI.ChosenMember" />, a row for each slot of the
    /// equipment database, laid out as <see cref="IMenuUIProvider.EquipSlot" />, and a list of the equipment inventory, a
    /// row a slot laid out as <see cref="IMenuUIProvider.EquipmentSlot" />, in pages of as many rows as it shows.
    /// </summary>
    public interface IEquipMenuUI : IMenuUI
    {
        /// <summary>Raised with a slot's place in the database as the player chooses its row.</summary>
        event Action<int> OnSlotChosen;

        /// <summary>Raised with a slot of the equipment inventory as the player chooses its row in the list.</summary>
        event Action<int> OnPieceChosen;

        /// <summary>Raised as the cursor lands anywhere, moved by the player or by the menu.</summary>
        event Action OnFocusChanged;

        /// <summary>Raised with the player's answer to the question asked, true for yes.</summary>
        event Action<bool> OnQuestionAnswered;

        /// <summary>
        /// Whether the menu moves on past the party to the characters who have joined outside it, as the layout's member
        /// says.
        /// </summary>
        bool IncludesReserve { get; }

        /// <summary>The slot whose row the cursor is on, by its place in the database; -1 while it is on anything else.</summary>
        int FocusedSlot { get; }

        /// <summary>The slot of the equipment inventory whose row the cursor is on; -1 while it is on anything else.</summary>
        int FocusedPiece { get; }

        /// <summary>
        /// What the members wear, what the party carries and the database defining both, which the rows show; set before
        /// the UI enters.
        /// </summary>
        void SetEquipment(IEquipmentStore worn, IEquipmentInventoryStore carried, IEquipmentDatabase equipment);

        /// <summary>
        /// Shows the member in roster record <paramref name="record" /> of the playthrough, -1 for none, and what they
        /// wear in each slot, with no change tried.
        /// </summary>
        void ShowMember(SavePreview playthrough, int record);

        /// <summary>
        /// Shows the member as <paramref name="trial" /> has them, a change tried and put back, beside how they are; null
        /// for no change.
        /// </summary>
        void ShowTrial(SavePreview trial);

        /// <summary>
        /// Lists the slots of the equipment inventory <paramref name="listed" /> marks, a slot to a row in the inventory's
        /// order, as it holds them now. It shows the page the cursor is on, or else the first.
        /// </summary>
        void ListPieces(bool[] listed);

        /// <summary>Moves the cursor to a slot's row, by its place in the database.</summary>
        void FocusSlot(int slot);

        /// <summary>Moves the cursor to a listed slot of the equipment inventory's row.</summary>
        void FocusPiece(int piece);

        /// <summary>Asks whether to take off everything that may come off.</summary>
        void AskToRemoveAll();

        /// <summary>Closes the question, focus going back to the entry it was asked from.</summary>
        void CloseQuestion();
    }

    /// <summary>
    /// The Shop menu's UI: the shop's name, the party's money, the shopkeeper's line for each moment, and a list of goods, a
    /// row each laid out as <see cref="IMenuUIProvider.ShopSlot" />, in pages of as many rows as it shows; how many are
    /// traded, and the party, for goods bought for one of them and who could wear a piece.
    /// </summary>
    public interface IShopMenuUI : IMenuUI
    {
        /// <summary>Raised with a row's place in the list as the player chooses it.</summary>
        event Action<int> OnRowChosen;

        /// <summary>Raised as the player changes how many, with what by, negative for fewer.</summary>
        event Action<int> OnQuantityStepped;

        /// <summary>Raised as the player settles on how many.</summary>
        event Action OnQuantityChosen;

        /// <summary>Raised as the cursor lands anywhere, moved by the player or by the menu.</summary>
        event Action OnFocusChanged;

        /// <summary>The row the cursor is on; -1 while it is on anything else.</summary>
        int FocusedRow { get; }

        /// <summary>
        /// The shop's name as its key's hash, the sheets its goods' text is in, by their names' hashes, and how many rows its
        /// longest list has now; set before the UI enters.
        /// </summary>
        void SetShop(ulong nameKey, ulong[] sheets, int rows);

        /// <summary>
        /// Lists these rows, greying each not offered. It shows the page the cursor is on, or the row how many of which, or
        /// who for, is being asked, or else the first; a cursor on a row no longer listed leaves it.
        /// </summary>
        void ShowRows(IReadOnlyList<ShopRow> rows);

        /// <summary>Shows what the party has to spend.</summary>
        void ShowMoney(uint money);

        /// <summary>Shows the party, each of the layout's <see cref="UI.PartyMember" />s from the playthrough.</summary>
        void ShowParty(SavePreview playthrough);

        /// <summary>
        /// Classes the party members in these roster records <c>rpg-cannot-have</c>, as those who cannot wear the piece the
        /// cursor is on, or have no room for goods bought for them, and no one else.
        /// </summary>
        void ShowCannotHave(int[] records);

        /// <summary>
        /// Whether any of the layout's members shows what a change would make of them, in a
        /// <see cref="UI.PartyMemberNumberChange" />, so that there is something to try a piece for.
        /// </summary>
        bool ShowsChanges { get; }

        /// <summary>
        /// Shows each party member as a change tried, and put back, would leave them, beside how they are: in the order
        /// <see cref="IMenuUI.GetShownRecords" /> lists them, null for one it leaves alone; none at all for no change.
        /// </summary>
        void ShowTrials(SavePreview[] trials);

        /// <summary>Shows the shopkeeper's line for a moment, and none of the others.</summary>
        void ShowLine(UI.ShopMoment moment);

        /// <summary>
        /// Asks how many of a row's goods, which alone takes the cursor until it is closed, starting on
        /// <paramref name="count" /> coming to <paramref name="total" />.
        /// </summary>
        void AskHowMany(int row, int count, long total);

        /// <summary>Shows how many as the player has changed it, and what they come to.</summary>
        void ShowHowMany(int count, long total);

        /// <summary>Closes the question of how many; the cursor is the menu's to move.</summary>
        void CloseHowMany();

        /// <summary>Moves the cursor to a row of the list.</summary>
        void FocusRow(int row);

        /// <summary>Moves the cursor to an entry, by its place among <see cref="IMenuUI.Entries" />.</summary>
        void FocusEntry(int entry);
    }

    /// <summary>The save slots' UI, shared by the Save and Load menus.</summary>
    public interface ISaveSlotMenuUI : IMenuUI
    {
        /// <summary>Raised with a save's index in the list as the player chooses its slot.</summary>
        event Action<int> OnSlotChosen;

        /// <summary>Raised when the player chooses the new save row, which only saving shows.</summary>
        event Action OnNewSaveChosen;

        /// <summary>Raised with the player's answer to the question asked, true for yes.</summary>
        event Action<bool> OnQuestionAnswered;

        /// <summary>
        /// Whether the slots are for saving, with a new save row, rather than loading; set before the slots.
        /// </summary>
        void SetSaving(bool saving);

        /// <summary>
        /// Shows a row for each save, laid out as <see cref="IMenuUIProvider.SaveSlot" />, focusing the one at
        /// <paramref name="focusIndex" />, or the first row below 0.
        /// </summary>
        void SetSlots(IReadOnlyList<SavePreview> slots, int focusIndex);

        /// <summary>The focused save's index in the list, or -1 when no save's row is focused.</summary>
        int GetFocusedSlot();

        /// <summary>Asks whether to write over the focused save.</summary>
        void AskToOverwrite();

        /// <summary>Asks whether to delete the focused save.</summary>
        void AskToDelete();

        /// <summary>Asks whether to try again a save that could not be written.</summary>
        void AskToSaveAgain();

        /// <summary>Asks whether to try again to delete a save that could not be deleted.</summary>
        void AskToDeleteAgain();

        /// <summary>Closes the question, focus going back to the row it asked about.</summary>
        void CloseQuestion();
    }
    /// <summary>The Controls page, opened from Config: the player's own bindings for the controls its layout lists.</summary>
    [MenuName(MenuIds.CONTROLS)]
    public interface IControlsMenu : IMenu
    {
    }

    /// <summary>
    /// The Controls page's UI: a button for each control in each control scheme, from the layout's
    /// <c>ControlRow</c>s, and a Reset to defaults button.
    /// </summary>
    public interface IControlsMenuUI : IMenuUI
    {
        /// <summary>Raised as the player chooses a control's button, by its place among the buttons.</summary>
        event Action<int> OnControlChosen;

        event Action OnResetPressed;

        int ButtonCount { get; }

        /// <summary>Every control the layout lists, one per row.</summary>
        IReadOnlyList<RebindableControl> Controls { get; }

        RebindableControl GetControl(int button);

        string GetScheme(int button);

        /// <summary>The panel the buttons are drawn on, whose text settings hold the icons they can show.</summary>
        IPanel Panel { get; }

        /// <param name="button">The button, by its place among them.</param>
        /// <param name="text">The control it is on, as rich text: its icon or its name.</param>
        void SetControlText(int button, string text);

        /// <summary>Shows or hides the prompt to press the control to bind.</summary>
        void ShowPrompt(bool shown);
    }
}

# RPGFramework.Menu

The menus of an RPG Framework game, as a module with a scene of its own: the title screen and its settings, and the
menus opened from the field. Menus are UI Toolkit documents, stacked one over another.

Requires Unity 6000.7 or newer, RPGFramework.Core and its shared types, RPGFramework.Menu.SharedTypes,
RPGFramework.DI, RPGFramework.Audio, RPGFramework.Hashing, RPGFramework.Localisation, Unity's Input System and
Unity.Mathematics.

---

## Installation

Add these lines to the `dependencies` in your project's `Packages/manifest.json`: Menu's own line, and one for every
framework package it uses, each at its release. Unity's Package Manager fetches a git package's dependencies only from a
registry, never from their repositories, so they must be listed too. If another package's list has already added a line,
it is the same line. The Input System, Unity.Mathematics and Burst come with Unity and need no line.

```json
"com.rpgframework.audio": "https://github.com/KandyMan1990/RPGFramework.Audio.git#v8.2.0",
"com.rpgframework.battle.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Battle.SharedTypes.git#v0.3.1",
"com.rpgframework.core": "https://github.com/KandyMan1990/RPGFramework.Core.git#v0.12.0",
"com.rpgframework.core.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Core.SharedTypes.git#v0.4.0",
"com.rpgframework.di": "https://github.com/KandyMan1990/RPGFramework.DI.git#v7.1.0",
"com.rpgframework.hashing": "https://github.com/KandyMan1990/RPGFramework.Hashing.git#v3.0.0",
"com.rpgframework.localisation": "https://github.com/KandyMan1990/RPGFramework.Localisation.git#v4.2.1",
"com.rpgframework.menu": "https://github.com/KandyMan1990/RPGFramework.Menu.git#v0.9.0",
"com.rpgframework.menu.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Menu.SharedTypes.git#v0.7.0"
```

---

## Getting started

Import the **Menu Sample** from the Package Manager. It is a menu scene with:

- a **Menu Module** object (GameObject > RPG Framework > Menu > Menu Module), which binds every menu and its UI, with
  the Panel Renderer they are drawn in;
- an installer binding the UI provider and the transition config;
- the menus' layouts, in `Layouts/`, with `Menus.uss`, the stylesheet they share, and a UI provider holding them —
  imported, they are your game's own to change;
- a transition config for menu changes, using your game's default transitions;
- the `InputAdapter` the menu module finds on entering, on the `UI` map of the RPG Framework Starter sample's actions;
- the text its layouts name, in five languages: **RPG Framework > Menu > Install Sample Text** copies it into
  `StreamingAssets/Localisation`, which a sample cannot put files in itself, and refuses a project with text of its own.

It runs as the title screen of the **Starter** sample's game (RPG Framework Starter), which says how to set it up. Then
make it your own:

1. **Give the Input Adapter your own actions**, the project-wide ones, and their `UI` map. The menus read its `Submit`
   (UI Toolkit's confirm), `Cancel`, `Delete`, which deletes the save the cursor is on, `PreviousMember` and
   `NextMember`, which move the Status, Magic and Equip menus between members and name entry between its pages of
   letters, and `Finish`, which moves name entry's cursor to its Confirm, so give your `UI` map those four button actions
   — the Starter's are Q or the pad's west button, 1 and 3 or the shoulder buttons, and P or the pad's start button.
2. **Make the layouts your own.** Each label and button names its localisation key with a `StaticLocalisedText`
   binding (RPGFramework.Localisation), and each menu loads the sheets its keys are in as it opens. They name the sample's
   sheets — `Generic`, `BeginMenu`, `ConfigMenu`, `PartyMenu`, `SaveMenu`, `StatusMenu`, `ItemMenu`, `Items`,
   `MagicMenu`, `Spells`, `EquipMenu`, `Equipment`, `ShopMenu`, `Shops`, `PartySelectMenu`, `NameEntryMenu`,
   `CodexMenu`, `Locations`, `Characters` and `Statuses` — so with text of your own, choose each label's key in the UI Builder, from a list of the keys your
   sheets hold, and add or leave out any text you like. A player build refuses a layout naming a key none of your sheets holds, or, before you have any sheets, one the installed text does not hold. **`Menus.uss`** holds how they
   look — the panel, its colours and borders, each menu's sizes — so restyling every menu is one file.
   **Every menu is one size, 1728 by 1003 units, in the middle of the screen**, its rule `.rpg-menu`, so a layout that is
   right on a 16:9 screen is right on any. For menus laid out from the screen's edges, change that rule to
   `width: auto; height: auto; flex-grow: 1; margin: 2% 5%;`. A backdrop behind a menu is an element beside its panel with
   `position: absolute` and all four sides 0, which fills the screen.
3. **In your global installer, bind `IMenuArgsStore` to `MenuArgsStore`**, so whatever opens the menus and the menu
   module share it. **Whatever opens the menu module names the menu in it first** — nothing is opened by default: your
   splash screen sets `new MenuArgs(MenuIds.Begin)` before it finishes, as the Starter's does, and the field names the
   party menu.
4. **Add the scene to your game's module and scene databases**, under `MenuConstants.MODULE_ID`.
5. **Export your Character Database** (RPGFramework.Core) from its inspector: the party menu,
   the Status, Item, Magic, Equip and Shop menus, party select, name entry and the save slots show each member's name and
   portrait from it. The menu module keeps the portraits in memory only while it is open.
6. **Export your Item Database** (RPGFramework.Core) from its inspector: the Item menu reads it, and its kinds' icons,
   from `StreamingAssets/Items.bin` as it opens, and lets it go as it closes.
7. **For magic, export your Spell Database and bind your `ISpellProvider`** (RPGFramework.Core, its README's
   *Spells*): the Magic menu reads the database from `StreamingAssets/Spells.bin` as it opens, and lists each member's
   spells as your provider holds them. A game without magic gives the Magic menu no layout and no entry.
8. **For equipment, export your Equipment Database and bind your `IEquipmentProvider`** (RPGFramework.Core, its
   README's *Equipment*): the Equip menu reads the database from `StreamingAssets/Equipment.bin` as it opens, and lets
   it go as it closes; your provider says what a piece gives. A game where nothing is worn gives the Equip menu no
   layout and no entry.
9. **For shops, export your Shop Database** (RPGFramework.Core, its README's *Shops*), and give your items and pieces
   prices: the Shop menu reads it from `StreamingAssets/Shops.bin` as it opens. A game with no shop gives the Shop menu
   no layout.

**Or make the layouts without the sample**, from **Assets > Create > RPG Framework > Menu > Layouts**: one entry per
menu, the save slot, the item slot, the magic slot, the equip slot, the equipment slot and the shop slot, or **All Menus** for every layout and a Menu UI Provider holding them, in the
folder selected.
They are the sample's, copied as new files of your own. Each refers to your menu stylesheet, found wherever it is by its
first line, `/* RPG Framework menus */`, or made beside the new layout if the project has none.

To replace a menu or a menu UI with your own, bind its interface — `IBeginMenuUI`, say — in the scene's installer: the
Menu Module binds each only where nothing is bound yet. A menu with commands — the title's, the Item, Equip and Shop menus' — is
replaced by a `partial` class implementing its interface's methods, as below.

### A menu of your own

A menu is named by the hash of its name, as `MenuIds` names the framework's — `MenuIds.Party` is `"Party"`'s. To add
one, a Bestiary, say:

1. **Name it**, in a class of your own, the name and its hash (RPGFramework.Hashing) side by side so they cannot
   differ:

   ```csharp
   public const string BESTIARY = "Bestiary";
   public static readonly ulong Bestiary = Fnv1a64.Hash(BESTIARY);
   ```

2. **Write it as a pair**: an interface deriving `IMenu`, **declared by its name**, and a class deriving
   `Menu<IBestiaryMenuUI>`; an interface deriving `IMenuUI` and a class deriving `MenuUI<IBestiaryMenuUI>`. The menu's
   constructor passes the base its UI, the input router, the menu module, the `ISfxPlayer`, the game's
   `ISystemSoundConfig`, Core's `IVariableMap` and `IMemoryService`, which grey its entries, and the
   `IChosenMemberStore`, which holds the party member an entry chose (`m_ChosenMember.Record`, -1 for none, for a menu
   shown on a member); it sounds the cursor
   itself, and `PlaySound(m_SystemSounds.Cancel)` plays any other. **Its entries need no code** (below): the base
   offers, greys and opens them. Override `CanOpen` for a condition of the menu's own, as the party menu greys Save
   without the save flag, or `CanCarryOut` for one on a command, as name entry greys Type with no keyboard.

   ```csharp
   [MenuName(GameMenus.BESTIARY)]
   public interface IBestiaryMenu : IMenu { }
   ```

   The UI's constructor passes its base your layouts, the text and Core's `IMarkupService`, which reads the layout's help
   line and any other `MarkupLabel` (below):

   ```csharp
   public BestiaryMenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService, IMarkupService markupService)
       : base(uiProvider, localisationService, markupService) { }
   ```

   **A menu opened on something says what**, after its name: a number, a character, a shop or a page of the codex
   (`MenuArgumentType`, in Menu.SharedTypes), as the Shop menu is declared
   `[MenuName(MenuIds.SHOP, MenuArgumentType.Shop)]` and name entry `MenuArgumentType.Character`. Left out, it is opened on
   nothing, as one declared `MenuArgumentType.CodexEntry` may be too. The menu reads the value as it enters, from
   `IMenuArgsStore`'s `Args.Argument`: the number itself, or the hash of the name picked. Another
   module's editor learns each menu's from Menu.SharedTypes' `IMenuNames`, so it can offer the right value.

   **Each command is a method on the interface**, marked `[MenuCommand]` and named by the method, which an entry's
   `command` names (below). It takes nothing, or an `int`: the chosen entry's place among the layout's entries, which
   tells apart two entries naming one command. Declare the class `partial`: Menu's source generator writes its
   `OnCommand`, calling the method an entry names, so a menu never writes one. A missing method, a class not
   `partial`, a command taking anything else, two commands of one name and a hand-written `OnCommand` are compile
   errors (`RPGMENU001` to `RPGMENU005`).

   ```csharp
   [MenuName(GameMenus.BESTIARY)]
   public interface IBestiaryMenu : IMenu
   {
       [MenuCommand]
       void Sort();
   }

   internal sealed partial class BestiaryMenu : Menu<IBestiaryMenuUI>, IBestiaryMenu
   {
       void IBestiaryMenu.Sort()
       {
           PlaySound(m_SystemSounds.Confirm);
           // …
       }
   }
   ```

   **A menu opens another on something as a field does**: it sets `IMenuArgsStore`, taken in its constructor, to that
   menu and its argument, then pushes it. The menu opened reads the store as it enters, so a menu reads its own as it
   enters too, before it opens any other. A list of shops, say, each entry naming one command:

   ```csharp
   void ICallShopMenu.Open(int entry)
   {
       PlaySound(m_SystemSounds.Confirm);
       m_ArgsStore.Set(new MenuArgs(MenuIds.Shop, m_Shops[entry]));
       m_MenuModule.PushMenu(MenuIds.Shop).FireAndForget();
   }
   ```

   A menu opening name entry needs a record in the Variable Map's `ChosenNames` for each character it names: Field's
   export counts the characters the fields' scripts name, but nothing reads a menu's code.

   **Mark each element the UI finds by name** with `[LayoutElement]` (RPGFramework.Menu.UI) on the field it fills,
   the name a constant the lookup uses too, so the check (below) can tell a layout that lacks it. The field's type is
   the element's; given a property, the field holds that property's binding instead. The attribute is left out of a
   player.

   ```csharp
   private const string PORTRAIT = "Portrait";
   private const string NAME     = "NameLabel";

   [LayoutElement(PORTRAIT)]
   private VisualElement m_Portrait;

   [LayoutElement(NAME, "text")]
   private DynamicLocalisedText m_Name;

   protected override void HookupUI()
   {
       m_Portrait = m_UIInstance.Q(PORTRAIT);
       m_Name     = (DynamicLocalisedText)m_UIInstance.Q(NAME).GetBinding("text");
   }
   ```

   **Name the rows the UI makes**, so that a way to one can be found: where a row is filled, `m_Selection.SetName(row, name)`
   with the hash of what it shows, zero for an empty one, as the Item menu names a row by its item. The layout's entries and
   party members are named for you: an entry by its `name` in the layout, or without one the menu it opens or its
   command, and a member by their character. Two entries running one command need a `name` on one of them; the Codex menu's
   are named by their categories. `IMenuUI.TryFindStep` gives the next press towards a name.
3. **Bind both, and add the menu to a `MenuDatabase`**, in the menu scene's installer, through its
   `IMenuDatabaseBuilder`. The database starts with the framework's menus; bound as `IMenuDatabase`, which only looks
   menus up, it replaces the one the Menu Module would bind.

   ```csharp
   public override void InstallBindings(IDIContainer container)
   {
       container.BindSingletonFromInstance<IMenuUIProvider>(m_MenuUIProvider);
       container.BindSingletonFromInstance<IMenuTransitionConfig>(m_TransitionConfig);

       container.BindTransient<IBestiaryMenu, BestiaryMenu>();
       container.BindTransient<IBestiaryMenuUI, BestiaryMenuUI>();

       MenuDatabase         menus   = new MenuDatabase();
       IMenuDatabaseBuilder builder = menus;

       builder.Add<IBestiaryMenu>(GameMenus.Bestiary);
       container.BindSingletonFromInstance<IMenuDatabase>(menus);
   }
   ```

4. **Give the Menu UI Provider its layout**: once the menu is declared, the provider's inspector lists it beside the
   framework's, each with a field for its layout.
5. **Open it**: an entry naming it in another menu's layout (below), `PushMenu(GameMenus.Bestiary)` from another menu's
   code, or `new MenuArgs(GameMenus.Bestiary)` in `IMenuArgsStore` from another module, as the field opens the party menu,
   with its argument second for a menu opened on something, or a field's script, `OPEN_MENU Bestiary`, the argument
   after the name, which Field's block editor offers as the menu declares it. An entry gives no argument: a menu opened
   on something is opened from a script, or from a menu of your own, which sets `IMenuArgsStore` first (step 2). The
   Codex, which may be opened on nothing, an entry opens as it does any other.

### An entry of your own

A menu's choices are **entries in its layout**, each a `MenuEntry` — so adding a Journal to the party menu, or taking
Load away, is an edit to the layout and nothing else:

```xml
<RPGFramework.Menu.UI.MenuEntry opens="Journal" when="JournalFound" help="PartyMenu/JournalHelp" text="Journal">
    <Bindings>
        <RPGFramework.Localisation.StaticLocalisedText property="text" key="PartyMenu/Journal"/>
    </Bindings>
</RPGFramework.Menu.UI.MenuEntry>
```

- **`opens`** names the menu it opens, the framework's or your own. Choosing it plays the confirm sound and opens it.
- **`chooses-member="true"`** has the player choose a party member first, for the menu it opens, as the party menu's
  Status does: choosing the entry plays the confirm sound and moves the cursor down the layout's `PartyMember`s who
  show someone, wrapping and scrolling to each, its help still the entry's; choosing one plays the confirm sound and
  opens the menu on them,
  and Cancel goes back to the entry. With nobody shown, choosing the entry plays the error sound. The menu it opens
  reads the member from `IChosenMemberStore`.
- **`command`**, instead, names work the menu carries out itself — the title's `NewGame` and `Quit`: a
  `[MenuCommand]` method on the menu's interface (above), playing its own sound, which the UI Builder then offers.
  A command may open a choice of
  member of its own, as the Item menu's Use does: `ChooseMembers` from the element the cursor is on, one member or all
  at once, answered in `OnMembersChosen` with their roster records and ended by `EndMemberChoice`, Cancel going back to
  that element.
- **`when`** names Bool variables in your variable map, one or several separated by commas —
  `when="HasMenuAbility, GfUnsealed"`: while any is false the entry is greyed — still on the cursor's path, choosing
  it playing the error sound — so your scripts set them as the story goes. Name each for what offers the entry
  (`GfUnsealed`, true until a seal clears it), as there is no "not" and no "or". Leave it empty to offer the entry
  always. A menu's own conditions come on top: the party menu's Save is greyed without the save flag.
- **`help`** is the key of a line saying what the entry does (below); its text, a localised text's binding, as any
  label's.
- An entry shows its own text, and holds whatever else you put in it.
- **`default-focus`** marks the entry the cursor starts on, while it is offered; otherwise it starts on the first. The
  cursor moves through a menu's entries in the layout's order, wrapping. They are checked again each time a menu over
  it closes, so an entry a menu turns on shows offered on the way back.
- An entry with neither `opens` nor `command` is its menu's own to handle, as Config's rows are, its sliders and the
  language taking left and right.
- **Nothing is typed in the UI Builder**: `opens` is a list of the declared menus, `command` of the commands the menus
  using the open layout declare (by your Menu UI Providers; none for a layout no menu has yet), `when` a list, each row
  one of your variable map's single Bools, and `help` of your sheets' keys. A name a list no longer holds is kept as it
  was, and checked (below).

### A help line

Put a **`MarkupLabel`** (RPGFramework.Core's) of the class **`rpg-help-line`** in a menu's layout, and it shows the `help`
of the entry the cursor is on, in the player's language, empty for an entry with none. A layout without one shows no help.
`Menus.uss` places the sample's across the top of the party menu, Config and the Item menu, where a row's help is its
item's description.

```xml
<RPGFramework.Core.UI.MarkupLabel name="HelpLine" class="rpg-ui-label rpg-help-line"/>
```

### Buttons, colours and numbers in a menu's text

**A help line's text, a codex entry's paragraphs and any `MarkupLabel` you place** read the commands a message does
(RPGFramework.Core's README, *Marked-up text in a menu*): `{Button Cancel} Back` shows the player's own control and
changes as they pick up a pad, and `{Var Money}` shows the party's money. An item's, a spell's or a ware's description
shows its own number too, `Restores {Amount} HP to one member.` Every other text, a name, a title or a plain label's, is
shown as written.

- **In a menu of your own**, the UI's constructor passes `MenuUI` Core's `IMarkupService`, and every `MarkupLabel` in the
  layout is read with nothing more. Attach one you add later yourself: `m_MarkupService.Attach(row)`.
- **Help for something that is no entry**, such as a row of your own list, is `GetHelp`, which gives a `MenuHelp`: a text
  alone, or an item's description with the two numbers its effect is given.

  ```csharp
  protected override MenuHelp GetHelp(VisualElement focused)
  {
      ItemDefinition item = ItemOf(focused);

      return new MenuHelp(m_LocalisationService.Get(item.DescriptionKey), item.FirstArgument, item.SecondArgument);
  }
  ```

- **A word needs its sheet loaded.** A menu loads the sheets its layout names, so a help line showing
  `{Text Items/Potion}` in a layout that names nothing of `Items` needs one that does: give a hidden label's text a
  `DynamicLocalisedText` of that sheet. The check below names the sheet.

### A notice

A **`MenuNotice`** says one thing over a menu and waits until it is read: what an item or a spell did, why it did nothing,
or why it cannot be used here. Put one last in the layout, inside the element holding the menu's styles, so it covers the
rest:

```xml
<RPGFramework.Menu.UI.MenuNotice name="Notice"/>
```

- **What the Item and Magic menus say is on the entry**: an item's *Used Text*, *No Effect Text* and *Refused Text*, and a
  spell's first two, each a key, and none says nothing, as most items should. In them `{Name}` is whom it was used on, as
  the layout's `PartyMember` names them in its `PartyMemberName`, so a layout without one leaves the name empty;
  `{Amount}` and `{Amount 2}` are what the effect answered it really did (RPGFramework.Core's README, *Items*).
- **Confirm, Cancel or a click closes it**, and so does time: `seconds`, ten where the layout says nothing, `0` to wait
  however long. The cursor goes back to where it was.
- **In a menu of your own**, `ShowNotice` shows any text by its key's hash, and calls you back once it has closed:

  ```csharp
  ShowNotice(Fnv1a64.Hash("Bestiary/NothingFound"), -1, 0, 0, null);
  ```

  Its arguments are the text, the roster record `{Name}` names (`-1` for no one), the two amounts, and what follows.

**The names are checked before a menu opens.** `[MenuName]` is read only in the editor and left out of a player. The
provider's inspector shows a declared menu with no layout, a layout no menu declares (with a button removing them), a
missing save slot, and a missing item, magic, equip, equipment or shop slot where the menu using it has a layout. A menu counts as opened where the framework opens it, where an entry opens it, and where another module's editor
says it opens it (Menu.SharedTypes' `IOpenedMenuNames`). It shows, too, what a layout names that your project does not
hold: an entry opening a menu nothing declares, or one that must be opened on something, which an entry cannot give, naming a command its menu does not declare, doing both, greyed by anything but a single Bool outside
Temp — each name of its `when` on its own, a row left at None among them — or with a help key none of your sheets
holds; a help line that is no `MarkupLabel`, a mistake in a help's or a `MarkupLabel`'s markup, in any language, a word in
one whose sheet the layout does not load, or a command in a text shown as written; an Item or a Magic layout with no `MenuNotice` while an item or a spell has a text to
show in one; a save slot showing a value that is not
a persistent variable, or a `SaveSlotText` showing one that is not a
`ULong`; a `PartyMember` showing a slot your `Party` does not hold, a `joined` one a place past your `Roster`'s
records, a `reserve` one a place past what your `Roster` could leave out of the party, or one both `joined` and
`reserve`; a `PartyMember` given a `party` anywhere but a slot in party select; party select's layout, where its UI is the framework's, without a
member for each of your `Party`'s slots in every party it shows, showing fewer parties than a script or a tutorial opens it for,
showing a slot or a reserve place twice, holding a `joined` member, or with fewer reserve places than your `Roster`'s
records less one; name entry's layout, where its UI is the framework's, with neither a `LetterPage` nor an entry naming
`Type`, with a page that names no letters or that does not name `ShowPage`, without an entry naming `Confirm`, or with a longest name that at three bytes
a letter does not fit your `ChosenNames`; a menu's layout showing some `joined` members but fewer than the roster's records, a `PartyMemberNumber`
showing a field your `Roster` lacks, or a member's element outside any `PartyMember`; a `PartyMemberStatuses` with no `sheet` while a status that outlasts a
battle has no icon, as it would show nothing for that one; a `PartyMemberNumberChange`
outside a `ChosenMember` or the Shop menu's `PartyMember`s, or a `PartyMemberEquipment` in a save slot or a menu that does not load your Equipment
Database; an item slot's, a spell's, an equip slot's, a piece's or a shop slot's element outside its own slot; a `ShopLine`
outside the Shop menu's layout; an element of the victory screens outside their layout or its pages, naming points no enemy gives, or, where
their UI is the framework's, that layout without a page or a `MenuNotice`; and an element a menu's UI finds by name (`[LayoutElement]`)
that its layout lacks, holds as another type, or binds otherwise. A menu's UI is the class implementing the UI's
interface its menu's class names; yours, if you bind one in the framework's place. The menu scene is checked the same
way as it loads in play mode, logging what is wrong, and a player build fails on it: the provider is found wherever your
scene's installer holds it. As the menu module enters in
play mode, every menu in the database is checked too: one added
but never declared, or added under another menu's id, is logged, and with a UI provider of your own rather than the
asset, so is a menu it has no layout for.

**What falls off the screen is a warning**, in the provider's inspector and as a player is built, never a reason to refuse
one, as you may keep a panel off the screen to slide it in. Each layout is laid out on a 16:9, a 16:10, a 4:3 and a 21:9
screen, and the first thing that does not fit is named:

```
ShopMenu (Shop): on a 21:9 screen 'Page' ends at 1150, below its foot at 1080, and 3 more fall off it
```

It sees the layout as its file has it, not what your menu fills in: a long word, or a list of your own, is for the Game view
to show. It leaves out the party members' places, as a menu hides one with nobody in it, and whatever is inside a scrolling
list.

---

### A tutorial that plays the menus

**A tutorial is a list of steps played on your real menus**: the cursor moves by itself, and a window of words waits at each
point. The player presses Confirm to read on or Cancel to end it, and nothing else they press does anything.

Write them in the Game Data window's **Tutorials** tab (RPG Framework > Game Data), in one Tutorial Database, its Create
beside it. Each has a name, the menu it opens and what that menu is opened on, its save, the localisation sheets its words
are in, and its steps:

| Step | Does |
| --- | --- |
| **Words** | shows a message window sized to its text, its top left corner where you put it in a frame 1920 by 1080 in the middle of the screen, with every command a message has: `{Button Confirm}` |
| **Go To** | moves the cursor to something by name, a press at a time |
| **Press** | presses Confirm, Cancel, a direction or any other button your menus read, as many times as you say |
| **Wait** | waits, beyond the usual pace |

```text
Step 1  Words   TutorialWords/EquipStart
Step 2  Go To   Weapon
Step 3  Press   Confirm
Step 4  Go To   IronSword
Step 5  Words   TutorialWords/EquipPieces
Step 6  Press   Cancel, 2 times
```

- **Go To finds its own way**, so a tutorial still works once an entry has moved or a list has grown. It goes to an entry,
  a member, an item, a spell, a piece, an equipment slot, a ware, a codex entry or a letter, picked from a list. It reaches
  only what presses lead to from where the cursor is: to go to something in a list, press Confirm to enter the list first.
- **Its last presses are the Cancels that leave the menu it opened**, as the tutorial is over when that menu closes, so the
  player sees the way out.
- **It plays on a scenario** (RPGFramework.Core's README, *Scenarios*), a made-up save holding whatever it needs to show.
  The player's own playthrough is put aside, and put back however the tutorial ends: what it buys or wears is undone. The play
  time and the countdown are held, and the player's settings stay their own.
- **Time Between Presses**, on the database, is the pace of them all, half a second to begin with.
- **It cannot open the title, Load, Save, Config, Controls or Language**, which write files or leave the menus, nor go to an
  entry that does. An item that starts a battle ends it.

**To play one from a field**, a script names it: `RUN_TUTORIAL Equipping`. The script goes on once the tutorial is over.

**To play one from the codex**, give the tutorial a **Codex Entry**. That entry's page then ends in *Show me how*, and a
tutorial played from anywhere makes its entry known, so the player finds it in the codex from then on, whether they watched
it to its end or not. One entry has one tutorial.

**To play one from a menu of yours**, set `IMenuArgsStore` to `MenuIds.Tutorial` and the tutorial's name, then open the menus as you would on any
other menu:

```csharp
m_ArgsStore.Set(new MenuArgs(MenuIds.Tutorial, Fnv1a64.Hash("Equipping")));
m_MenuModule.PushMenu(MenuIds.Tutorial).FireAndForget();
```

It needs no layout and nothing bound. **Export** writes `Tutorials.bin` to StreamingAssets, as a player build does, and stops
at what it can tell is wrong: a name nothing has, a key no sheet has, a mistake in a text's commands, a sheet left off the
tutorial's list, a menu it cannot open. It cannot tell whether the cursor will reach something, such as an item the scenario
does not carry: the editor logs an error naming the tutorial and the step as it plays, and carries on.

**Try it as you write it**, with the buttons in the Tutorials tab. Each plays the tutorial as it is there, exported or not,
over the first menu that is open and taking input, and starts the game, from the first scene in your build's list, where it is not
running:

| Button | Does |
| --- | --- |
| **Play**, below the steps | plays it as the player will see it |
| **Play To Here**, on a step | takes the steps before it without their pauses or their words, and stops there until you press Confirm |
| **Record**, below the steps | takes the steps there are, then gives you the menus, and adds what you press to the steps |

- **Drag the words** on the Game view while they show, however it was played: the step's place follows.
- **Recording listens to keys or a pad**, not to the mouse. Moving the cursor becomes one *Go To*, for what it comes to rest on;
  Confirm, Cancel, a number stepped and a page turned become *Press*. It ends as you back out of the last menu, those Cancels
  recorded with the rest. Then put the words in between.
- **To record more onto a finished tutorial**, delete the Cancels at its end first, as they close the menus before you are
  given them.
- Each thing recorded is a step of its own to undo, and is kept as you leave play mode.

## How it works

- **The menu module keeps a stack.** It opens the menu named by `IMenuArgsStore` as it enters, `PushMenu` opens another
  over it, and `PopMenu` closes the top one, suspending and resuming the menu beneath. When the stack empties, the game
  returns to the module it came from: the field, from the party menu, for instance. A menu leaves the module with an
  outcome of its own through `RequestModuleChange`, the screen left covered, as a load is, or `LeaveUncovered`, every
  menu closed and the module beneath shown again first, so the change that follows covers it with a transition of its
  own, as a battle from an item does.
- **Every menu change covers the screen** and reveals it again, with the transitions your **Menu Transition Config**
  names (Create > RPG Framework > Menu > Menu Transition Config), bound by your menu scene installer as
  `IMenuTransitionConfig`, as the sample's is: empty for your game's default transitions, or none at all, the menus then
  swapping at once.
- **Each menu is a pair**: a menu for what it does and a menu UI for how it looks, the UI built from the
  `VisualTreeAsset` the **Menu UI Provider** asset holds under the menu's name (Create > RPG Framework > Menu > Menu UI
  Provider): its inspector lists every declared menu — `Begin`, `Config`, `Language`, `Controls`, `Party`, `Save`,
  `Load`, `Status`, `Item`, `Magic`, `Equip`, `Shop`, `PartySelect`, `NameEntry`, `Codex` and `Spoils` for the framework's, Save
  and Load sharing the sample's save slots layout,
  and any of your own. The package ships no layouts of its own: the sample's are the starting point. **A menu needs a layout only where something opens it**: an entry of
  another menu's layout, or the framework itself, which opens `Begin` and `Language` from the title, `Party` and
  `Save` from the field, `PartySelect` and `NameEntry`, which may be opened alone, `Shop` where your Shop Database holds a shop, and `Spoils` where an enemy of yours gives something. A game without a Status, Item, Magic or Equip menu leaves out its layout and its entry. A layout keeps the names of the elements
  its UI looks for — Config's `MusicVolumeBtn`, `SaveTitleLabel` — of the type it looks for, Config's rows entries, and
  its text's keys are its own; its entries need no names. The provider's inspector says which are missing.
- **The cursor moves the same way by key, pad or pointer**, between each menu's buttons, with the cursor sound, and
  nothing in a menu reacts while the screen fades. A button is any element the menu links (Core's `SelectionScope`):
  the sample's are plain labels, found by name. The hand is Core's `.rpg-selectable:focus`, which your stylesheet can
  restyle. A menu and its UI are bound transient, as the sample binds them:
  each menu listens to its own UI.
- **Sounds are your game's system sounds** — the cursor, a confirm, a cancel, an error, a new game, a load and a save
  — which your game picks in Core's **System Sound Config**. Choosing an entry plays the confirm sound, moving between
  them the cursor sound. The menus play them, never their UIs: a UI reports what the player did and holds no audio
  player, so a menu UI of your own plays nothing either.
- **Settings are read and written through Core's settings store** and written to its settings file, never the save,
  and the music and sound effect volumes are applied as the title opens.

---

## The menus

- **Begin**: the title screen. Its choices are entries in its layout, so you can add your own — Credits, a menu of
  yours — or leave Quit out, as a console game has none.
  - **New Game** (`command="NewGame"`) begins a new game in memory, writing nothing until the player saves, and starts at once in the module
    your variable map names as the start.
  - **Load Game** opens the Load menu, and is greyed while there is no save to load. The cursor starts on it when there
    is one (`default-focus`), and on New Game when there is not.
  - **Settings** opens Config, so the player can set their preferences before starting or loading a game; closing it
    comes back to the title. Its label is `Generic/Settings` in the sample's layout, as the Party menu's is.
  - On the very first launch, before the player has chosen a language, it shows the Language menu first, starting on
    the device's language or the nearest the game ships. Afterwards it applies the language the player chose.
  - **Debug Room**, between Settings and Quit, only where `ENABLE_RPG_FRAMEWORK_DEBUG` is defined, begins a game in
    memory as New Game does and opens the Debug Room package's room through `DebugMenuOutcomes.DEBUG_ROOM`. The
    entry is added in code, before Quit's or after the last, so your layout needs nothing for it.
  - **Quit** (`command="Quit"`) plays the cancel sound out and quits.
- **Controls**, opened from Config's Controls button: each control's key and pad button, by its icon where the screen's
  Panel Settings have one for it and otherwise by name (Core's README, *Button icons*), chosen to rebind by pressing
  the new one, waiting a few seconds cancelling, a clash swapped, and Reset to defaults. **Its layout lists the
  controls**: a `ControlRow` per control, naming the actions it rebinds as one (`actions="Player/Confirm, UI/Submit"`)
  and, for a direction, its `part` (`up`), with a button per control scheme named for the scheme — add a row for an
  action of your own.
- **Config**: the language, the controls, how the game is shown, music and sound effect volumes and the message speeds,
  each heard or seen as it is changed, and written when the menu closes. **How the game is shown is entries of your
  layout's**, any of which it may leave out, stepped with left and right and taking effect at once (Core's README, *The
  display*). Each shows its value at its right, in a label of the class `rpg-menu-value`:
  - **`FullScreenEntry`**: On or Off, the keys in `on` and `off`. Off opens the largest window of the Resolution entry's
    that fits the display.
  - **`ResolutionEntry`**: in a window, the sizes in `sizes` (`1280x720, 1920x1080`; the usual five up to 3840x2160 where
    it says nothing) that fit the display; in full screen, the sizes the display lists.
  - **`FrameRateEntry`**: `rates`, each a number of frames a second, `vsync`, `display` for the display's own, or
    `unlimited`; a number above what the display shows is left out. `vsync` and `unlimited`, the attributes, are the keys
    of what those two are called.
  - **`GraphicsEntry`**: `levels`, quality levels of your project by name (`levels="Performance, Quality"`), each called
    what the key of its own name says in `sheet`. It offers those the platform has, so one layout can name every
    platform's.

  The first three are taken out of the page where the game has no window of its own, as on a console, and Graphics where
  the platform has fewer than two of its levels, so each stands on its own in the layout, in no row of its own that would
  be left behind. The sample's layout holds the first three; Graphics is yours to add, once your project has levels to
  offer:

  ```xml
  <RPGFramework.Menu.UI.GraphicsEntry name="GraphicsBtn" help="ConfigMenu/Graphics_Help" levels="Performance, Quality" sheet="ConfigMenu" text="Graphics">
      <Bindings>
          <RPGFramework.Localisation.StaticLocalisedText property="text" key="ConfigMenu/Graphics"/>
      </Bindings>
  </RPGFramework.Menu.UI.GraphicsEntry>
  ```
- **Language**: every language the game ships, written when the menu closes.
- **Party**: the menu opened from the field, showing the party, Item, Magic, Equip, Status, Order, Party, Config, Save and Load, with the location name and a live clock:
  the play time as hours and minutes, or the countdown as minutes and seconds in its place while it is on screen, the
  colon blinking once a second. Its choices are entries in its layout, with a help line: Save is offered only when the
  field allows saving, and is greyed out otherwise; Party, opening party select, only while your `PartySelectEnabled`
  allows it and two have joined. Loading from here leaves the field under the menu behind and enters
  the save's. The sample's party is a row a slot down its left, each member's portrait and name; show more of a member
  as the party point below says. **The party's money** shows in a label named `MoneyLabel`, where the layout has one.
  - **Order**, an entry with `command="Order"`, lets the player rearrange the party. Confirm on a member marks them,
    classed `rpg-marked`, and Confirm on another has the two change places at once, the cursor staying where it is for the
    next. The marked one chosen again, or Cancel, puts the pick back, and Cancel with none marked returns to the entry. It is
    greyed with fewer than two in the party. An empty slot is not shown, so nobody moves into one here, and a member marked
    `reserve` or `joined` does not take the cursor. Somebody `Locked` may be moved.
  - **Whether that changes who the player walks as is your game's choice**, by Core's `Leader` (Core's README, *The
    leader*). To keep the order your game's, leave the entry out, or give it a `when`.
- **Status**: one party member's values, on the one screen its layout makes, from the party menu's Status entry. It
  opens on the member chosen there — the sample's entry has `chooses-member="true"` — or, opened by an entry without
  it, on the first in the party. `PreviousMember` and `NextMember` move to the previous or next member, wrapping round, with the
  cursor sound: the party in slot order, empty slots skipped, and then, where the layout's member says
  `includes-reserve="true"`, every character who has joined but is not in the party, in roster order. With one member
  they do nothing. Cancel goes back to the party menu.
  - **The member shown is a `ChosenMember` named `Member`**, which holds the same elements a `PartyMember` does —
    `PartyMemberPortrait`, `PartyMemberName`, `PartyMemberNumber` and any of your own — each showing the member it is
    on, so the layout names `Level`, not a record. The sample's shows the portrait, the name, `Level`, `Hp` over
    `MaxHp`, and their statuses by icon and name.
  - **For several pages, or tabs**, bind `IStatusMenu` to a menu of your own, as any menu is replaced.
- **Item**: the party's items, from the party menu's Item entry: a row for each slot of Core's inventory, in pages,
  beside the party. It opens on the list, on its first row, as if Use had been chosen.
  - **Its commands are entries** naming `command="Use"`, `"Rearrange"` and `"Sort"`, a row along the top: left and
    right move between them. Cancel on the list goes back to them, on the entry the list was opened by, and Cancel
    there goes back to the party menu.
  - **The list is a `ScrollView` named `Items`**, shown a page at a time: a page is as many rows as it shows, the
    sample's ten. Up and down wrap within the page, and left and right turn it, wrapping round the pages. Two
    labels, `Page` and `Pages`, show the page and how many there are, in the language's digits; the sample puts a
    `/` between them under the list.
  - **Use** uses an item, by Core's `IItemUseService` and the effects your game binds (Core's README, *Items*):
    - an empty row, or an item the menu cannot use now, plays the error sound: one not usable in the menu, one whose
      effect your game has no code for, or one its effect refuses now, as a tent away from a save point. Such a row is
      grey, decided again after every use;
    - an item with no target is used at once;
    - an item with a target plays the confirm sound and moves the cursor to the layout's `PartyMember`s who show
      someone, as an entry choosing a member does, on the first if it finds its target, on the first it would change.
      An item for all of them gives every one the class `rpg-targeted`, the cursor shown on each in `Menus.uss`, and
      does not move. Choosing plays the error sound where it would change no one. Cancel goes back to the row;
    - used, one is taken and its effect's sound plays, or the confirm sound where it has none; the list and the party
      show what changed, and the cursor stays on the member while any of the item is left, or goes back to the list;
    - an effect answering an outcome — `MenuOutcomes.START_BATTLE`, the battle in the `BattleArgs` it stored — leaves
      the menu with it, through `LeaveUncovered`, to the module beneath and then the battle, which returns to it.

    Whom it can be used on is the layout's: the sample's members are the party's slots, and members marked `joined`,
    one for each record of your roster, offer everyone who has joined, in or out of the party.
  - **Rearrange**: confirm marks a slot, an empty one too, and confirm on another swaps the two. The same item twice —
    the marked slot itself, or two empty slots — plays the error sound, and Cancel clears the mark.
  - **Sort** orders the inventory by kind, in the order your Item Database lists its kinds, then in its order of items,
    empty slots last, and puts the cursor on Use. Bind an `IItemSortOrder` (RPGFramework.Core) of your own for another
    order.
  - **Lists by kind**: an entry may list only some of the party's items, by the kinds your Item Database declares. Make
    it an **`ItemMenuEntry`** and name **`kinds`**, the only kinds it lists, packed with no blank rows, or
    **`except-kinds`**, the kinds it leaves out, every other slot listed, empty ones as blank rows so Rearrange can
    still move an item into a gap. Several are separated by commas, and the UI Builder offers each from your
    database's kinds. An entry naming neither, or a plain `MenuEntry`, lists every slot, as the sample's one list
    does. So a key items list is one more entry with the command Use:

    ```xml
    <RPGFramework.Menu.UI.ItemMenuEntry command="Use" except-kinds="Key" help="ItemMenu/UseHelp" text="Use"/>
    <RPGFramework.Menu.UI.ItemMenuEntry command="Use" kinds="Key" help="ItemMenu/KeyItemsHelp" text="Key Items"/>
    ```

    The menu opens on what the first Use entry lists, and choosing Use or Rearrange shows what its entry lists; with
    nothing listed, it plays the error sound and the cursor stays on the entry. Rearrange in a packed list swaps the
    two slots its rows stand for, and Sort always sorts the whole inventory, then lists what the first Use entry does.
    Tabs, as a modern game shows its categories, are the same entries laid out as tabs.
  - **Each row has a layout of its own**, the **Item Slot** on your Menu UI Provider. **`ItemIcon`** shows the icon of
    the item's kind, **`ItemName`** its name, naming the sheet your items' names are in, as `Items`, and
    **`ItemCount`** how many the party has. An empty slot's row hides what it holds, keeping its place; an item the menu
    cannot use now gives its row the class `rpg-unusable`, grey in `Menus.uss`, and the row Rearrange marks has
    `rpg-marked`.
  - **Anything else is an element of your own** implementing `IItemSlotElement`, which is handed each slot's item, as
    your database defines it, its count and the database — a mark on the items a battle can use, say:

    ```csharp
    [UxmlElement]
    public sealed partial class BattleMark : Label, IItemSlotElement
    {
        void IItemSlotElement.Show(ItemDefinition item, int count, IItemDatabase items, ILocalisationService localisation)
        {
            style.visibility = item != null && item.UsableInBattle ? Visibility.Visible : Visibility.Hidden;
        }
    }
    ```
- **Magic**: a party member's spells, from the party menu's Magic entry: a row for each place of the member's list,
  as your `ISpellProvider` holds it, in pages, beside the party. It opens on the member chosen there — the sample's
  entry has `chooses-member="true"` — or the first in the party, on their first place, and has no commands: Cancel goes back to
  the party menu.
  - **The member is a `ChosenMember` named `Member`**, as the Status menu's is, and **`PreviousMember` and
    `NextMember`** move between members as they do there, with the cursor sound. The cursor goes back to the place it
    was last on for each member while the menu is open.
  - **The list is a `ScrollView` named `Spells`**, with `Page` and `Pages`, paged as the Item menu's list is.
  - **Casting**, by Core's `ISpellCastService`, the effects your game binds and your provider (Core's README,
    *Spells*):
    - an empty place, or a spell the member cannot cast now, plays the error sound: one not castable in the menu, one
      whose effect your game has no code for or refuses now, or one your provider says the member cannot cast — none
      left, too little MP. Such a row is grey, decided again after every cast;
    - a spell with no target is cast at once;
    - a spell with a target plays the confirm sound and moves the cursor to the layout's `PartyMember`s, as an item
      does, starting on the first it would change where it finds its target, or on them all at once. Choosing plays
      the error sound where it would change no one; `PreviousMember` and `NextMember` do nothing meanwhile, and Cancel
      goes back to the row;
    - cast, the caster pays as your provider says and its effect's sound plays, or the confirm sound where it has
      none; the list and the party show what changed, and the cursor stays on the member while the caster can cast
      the spell again from its place, or goes back to the list;
    - an effect answering an outcome leaves the menu with it, as an item's does.
  - **Each row has a layout of its own**, the **Magic Slot** on your Menu UI Provider. **`SpellName`** shows the
    spell's name, naming the sheet your spells' names are in, as `Spells`, and **`SpellNumber`** the number your
    provider gives its place — what is left, or what a cast costs. An empty place's row hides what it holds; a spell
    the member cannot cast now gives its row the class `rpg-unusable`.
  - **Anything else is an element of your own** implementing `ISpellSlotElement`, which is handed each place's spell,
    as your database defines it, and its number.
  - **Exchange, sort or a stock to discard** are a game's own: bind `IMagicMenu` to a menu of your own, as any menu is
    replaced.
- **Equip**: what a party member wears, from the party menu's Equip entry: a row for each slot your Equipment Database
  declares, showing what is worn there, beside a list of what the slot the cursor is on could take, in pages. It opens
  on the member chosen there — the sample's entry has `chooses-member="true"` — or the first in the party, on their first slot.
  - **The member is a `ChosenMember` named `Member`**, as the Status menu's is, and **`PreviousMember` and
    `NextMember`** move between members as they do there, with the cursor sound, while the cursor is not in the list.
  - **The slots are made in an element named `Slots`**, a row each; whatever the layout holds there is for the UI
    Builder, and goes. **The list is a `ScrollView` named `Pieces`**, with `Page` and `Pages`, paged as the Item
    menu's list is: the pieces the member could put on in that slot now, as Core's `IEquipService` and your provider
    decide.
  - **Choosing a slot** moves the cursor into the list with the confirm sound, or plays the error sound when nothing is
    listed. **Each piece the cursor lands on is tried on the member**, and a **`PartyMemberNumberChange`** in the
    member shows what a number would become (below). **Choosing a piece puts it on**, what came off going back, with
    the slot's own sound or the confirm sound, and the cursor goes back to the slot. Cancel in the list goes back to
    the slot, and anywhere else to the party menu.
  - **Delete on a slot takes off what it holds**, with the cancel sound, where your database lets the slot be empty and
    what comes off has room to go back, and otherwise plays the error sound.
  - **Remove All and Optimise are commands**: entries with `command="RemoveAll"` and `command="Optimise"`, the sample's
    in a row beside the member, up from the first slot. Remove All asks first, with No selected, and takes off whatever
    can come off; Optimise puts on what Core's `IEquipmentOptimiser`, or the one you bind, thinks best. Either plays the
    error sound where nothing would change. A layout offering Remove All holds a `QuestionPanel` with a `YesBtn` and a
    `NoBtn`, as the save slots' does; one without it needs none.
  - **Each slot has a layout of its own**, the **Equip Slot** on your Menu UI Provider: **`EquipSlotName`** shows the
    slot's name, naming the sheet your slots' names are in, as `Equipment`, and **`EquipmentIcon`** and
    **`EquipmentName`** what is worn there, nothing for an empty slot. **Each row of the list** is the **Equipment
    Slot**: `EquipmentIcon`, `EquipmentName` and **`EquipmentCount`**, how many the party carries. The help line shows
    the description of the piece worn in a slot, or of a row's.
  - **Anything else is an element of your own** implementing `IEquipSlotElement`, which is handed the slot, or
    `IEquipmentElement`, which is handed a piece, as your database defines it, how many are carried (none for a
    slot's) and the database.
- **Shop**: buying and selling, in the shop its argument names: whatever opens the menus sets it beside the menu,
  `new MenuArgs(MenuIds.Shop, Fnv1a64.Hash("GeneralStore"))`, the hash of the shop's name in your Shop Database. It
  opens on its commands, what the shop sells listed already.
  - **Buy, Sell and Leave are commands**, entries with `command="Buy"` and so on, a row across the top in the sample;
    without a Leave entry, Cancel leaves. **Buy lists what the shop sells now, Sell everything the party carries**: the
    items, the pieces, then goods of your own. Each keeps its place in its list while the shop is open.
  - **The list is a `ScrollView` named `Wares`**, with `Page` and `Pages`, paged as the Item menu's is. What cannot be
    traded now is listed all the same, its row given the class `rpg-unusable`; choosing it plays the error sound, and
    the shopkeeper says why.
  - **Choosing a row asks how many**, in an element named `QuantityPanel` holding the labels `Quantity` and `Total`:
    left and right change it by one, up and down by ten. Confirming trades them, with the Shop Database's trade sound
    or the confirm sound, and Cancel goes back to the row.
  - **Goods of your own bought for a member ask who they are for** first, among the layout's `PartyMember`s, and then
    how many where your provider wants both (RPGFramework.Core's README, *Shops*). A member with no room for what the
    cursor is on has the class `rpg-cannot-have`. A layout with no `PartyMember` sells none of these.
  - **A piece of equipment is tried on everyone the layout shows** as the cursor lands on it in Buy, before it is bought:
    in the first empty slot that takes it, or the first that does. A `PartyMemberNumberChange` in their `PartyMember`
    shows what a number would become, and a member who cannot wear it has the class `rpg-cannot-have`. Nothing is worn;
    the Equip menu puts it on. The sample shows `Attack` and `Defence`.
  - **`ShopLine`** is one of the shopkeeper's lines, a label shown at its `moment` alone — `Welcome`, `Buying`,
    `NotEnoughMoney`, `Traded` and the rest the UI Builder lists. Place those you want. The shop's name shows in a label
    named `ShopName`, its text bound to the sheet your shops' names are in, and the party's money in `MoneyLabel`.
  - **Each row has a layout of its own**, the **Shop Slot** on your Menu UI Provider: **`ShopWareIcon`**,
    **`ShopWareName`**, **`ShopWarePrice`**, what one costs or sells for, and **`ShopWareCount`**, how many the party
    carries, empty as goods are bought for a member. The help line shows the goods' description.
  - **Anything else is an element of your own** implementing `IShopWareElement`, which is handed the row: the goods, the
    provider they come from, their price and how many are carried.
- **Party select** (`PartySelect`): who is in the party, from the party menu's entry. Its layout holds a `PartyMember`
  for each of your `Party`'s slots and a `PartyMember reserve="true"` for each place of the reserve, as many as your
  `Roster`'s records less one; the sample's are two columns, the party and the reserve. It opens on the party as it is,
  then everyone who has joined outside it in roster order, then empty places, the cursor on the first. Up and down move
  within a side; left and right cross to where the cursor last was on the other.
  - **Confirm picks a place**, classed `rpg-marked`; Confirm on another has the two change places, a member or an empty
    place alike: two in the party reorder it, a slot and the reserve exchange a member, an empty slot takes one in.
    Cancel puts a pick back. A member whose `Roster` record is `Locked` changes places only
    within their party, and never leaves the reserve, classed `rpg-locked` there; an empty
    place stays shown, classed `rpg-empty`, so the cursor can rest on it.
  - **Cancel leaves, writing the party**, but plays the error sound and stays while the first slot is empty,
    everyone in the party is knocked out (0 HP), or a slot is empty that someone in the reserve could fill — unless
    your `PartyMayBeShort` lets a party be short.
  - **Several parties at once**: opened on a number, as Field's `OPEN_MENU PartySelect 2` opens it, it shows that many
    parties, from the first, and the one reserve they share; an entry, or no number, opens it on the party being played. Give
    each further party's `PartyMember`s its number, `party="1"` for the second, and the layout's root is classed
    `rpg-parties-2` while two are shown, for your stylesheet to make room; the sample's has two. Left and right go from one
    party to the next and then to the reserve. It cannot be left until every party shown has somebody in its first slot and somebody standing,
    and somebody in a party it does not show cannot be reached.
- **Name entry** (`NameEntry`): the player names one character, opened with `MenuArgs.Argument` the hash of their name in
  your Character Database, as Field's `OPEN_MENU NameEntry` opens it from a script, so a pet or a summon is named as a member is, its entry there being enough. It always starts
  from the character's own name in the player's language. Cancel takes the last letter off, `Finish` moves the cursor to
  Confirm, and **only Confirm leaves**, refusing an empty or blank name with the error sound. The name is kept by
  character in Core's `ChosenNames`; the character's own name, confirmed, is kept as none, so it follows the player's
  language.
  - **The letters are text in your spreadsheet**, a page to a key: each line a row, each letter a place, a space a gap.
    A **`LetterPage`** is the layout's entry for a page, `command="ShowPage"`, its `letters` naming the key. Have as many
    as you like: **one whose text is empty in a language is left out in that language**, so Japanese fills kana pages
    that English leaves empty. A cell starting with `=`, `+`, `-` or `'` is read by a spreadsheet as its own.
  - **`NamePlaces`**, named `Name`, shows the name, its `longest` the most letters one may have; a letter past it, or
    past the bytes your `ChosenNames` holds, is refused with the error sound. The letters go in the element named
    `Letters`. `rpg-letter`, `rpg-name-place`, `rpg-empty` and `rpg-next`, the place the next letter goes in, are in
    `Menus.uss`.
  - **Its other entries** name `Type`, `Space`, `Delete`, `Default`, which puts the character's own name back, and
    `Confirm`, the only one it cannot do without. Past either end of a row of letters the cursor goes to the entries, and left or right
    from them back to the letter it was on.
  - **`Type` opens a text field** on the name so far, for a keyboard, an IME or a phone's on-screen keyboard, so a language
    with too many letters for pages, such as Chinese, needs only this entry. Enter, a pad's Submit, closing an on-screen
    keyboard or moving the cursor elsewhere takes what was typed; Escape or a pad's Cancel leaves the name as it was.
    Either way the player is back on the entries, and Confirm still decides. Any character may be typed but control ones
    and line breaks, and a name too long is cut to the letters that fit. While the field is open your actions do nothing
    in the menu, as the keys they are on are letters too. The entry is greyed where there is no keyboard of either kind.
    The layout needs a `TextField` named `NameField` in an element named `TypingPanel`, which the sample's styles lay
    over the whole menu, so the pointer reaches nothing beneath.
  - **A `ChosenMember`**, if you place one, shows who is being named: their portrait.
- **The victory screens** (`Spoils`): what a battle gave, before the player is back where it began. No entry opens them: the
  battle leaves what it gave in **`IBattleSpoilsStore`** (RPGFramework.Battle.SharedTypes' README), and your game's module
  router opens them where there is something in it, as the default router does. So a game whose battles give nothing needs no
  layout for them.
  - **The layout holds pages**, each a **`SpoilsPage`**, shown one at a time in their order; a game wanting one screen makes
    one page. The sample's is one, of panels: the party with what each gained, the money, and the items. On a page go:

    | Element | Shows |
    | --- | --- |
    | `SpoilsGained` | the points of the kind its `points` names that are still to count: a member's inside a `PartyMember`, the party's own anywhere else |
    | `SpoilsToNext` | how many more of them they need for their next level, falling as they count |
    | `SpoilsRaised` | how much a level has added to a field of theirs, `+2`, beside a `PartyMemberNumber` of the same field |
    | `SpoilsMoney` | the money still to count |
    | `SpoilsGoodsRow` | one kind of goods won, through the shop slot's elements (`ShopWareIcon`, `ShopWareName`, `ShopWareCount`) and **`SpoilsGoodsText`**, their description |

  - **A press starts the page's count, another finishes it**, and the next goes on: to more goods where the page has fewer
    rows than were won, to the next page, and at last back. Cancel does nothing, as there is nowhere to go back to.
  - **Members gain as it counts**, so their level, and whatever your `IGrowthProvider` raises (RPGFramework.Core's README,
    *Experience and levels*), change before the player's eyes. What it says of a level, a spell learnt, shows in the layout's
    `MenuNotice` once the count ends, one after another, so the layout needs one.
  - **The goods are the party's as the screens open**, in full whatever is shown. Any a slot has no room for are lost, and
    their row says so.
  - **What no page shows is given all the same**, at once, so a game that would rather not show its money leaves it out.
  - **Words that show only sometimes** are labels your stylesheet shows by a class, as the sample's *Level up!* and *No items
    found* are in `Menus.uss`:

    | Class | On | When |
    | --- | --- | --- |
    | `rpg-grew` | a `PartyMember` | they have gained a level from what was counted |
    | `rpg-won-none` | a `PartyMember` or a `SpoilsPage` | nothing it shows was won |
    | `rpg-no-goods` | a `SpoilsPage` | it lists goods and none were won |
    | `rpg-no-room` | a `SpoilsGoodsRow` | the party could not take them all |
    | `rpg-page-out` | a `SpoilsPage` | it has yet to come in: until it is shown, and the first until the screen is revealed too |

  - **How a page comes in is your stylesheet's**, by a transition from what `rpg-page-out` gives it. The sample gives it nothing,
    so its page is there as the router's reveal clears the screen. A page fading in, or two panels sliding in from either side,
    which suit one opened over a battle still in sight, are:

    ```css
    .my-page { transition-property: opacity; transition-duration: 0.3s; }
    .my-page.rpg-page-out { opacity: 0; }

    .my-panel { transition-property: translate; transition-duration: 0.5s; }
    .rpg-page-out .my-left-panel { translate: -150% 0; }
    .rpg-page-out .my-right-panel { translate: 150% 0; }
    ```

    Far enough to be off the widest screen you support: a percentage is of the panel's own size. The class is only ever there
    in the running game, so the UI Builder shows the page as it is once in.
  - **A page with nothing to show is shown to say so**, unless it is marked `skip-when-empty="true"`, as a page of ability
    points few battles give might be.
  - **How long a count takes and what it sounds like** is a **Spoils Config** (Create > RPG Framework > Menu > Spoils Config),
    in the Menu Module's own field: the seconds a point, so that a few are soon counted, and the longest any number takes,
    either `0` for at once; a sound looping as it counts, one for a level gained and one as goods are shown. **The one a menu
    module starts with makes no sound**, so make your own to hear any.
  - **Over the battle**: the router can leave the arena under them and in sight as they open (RPGFramework.ModuleRouter's
    README). What shows of it is your layout's, panels on nothing or a frame filling the screen. The menu scene's camera draws
    before any other, its depth below theirs, so the arena paints over its background.
- **Codex**: a journal, a quest log, a bestiary, tutorials — each a category of your Codex Database (RPGFramework.Core's README,
  *The codex*), its entries listed as scripts and battles make them known. The sample's party menu opens it.
  - **Each category is an entry**, a **`CodexMenuEntry`** with `command="List"`, its `category` picked from your Codex
    Database, a row across the top in the sample. It opens on the first's list, the cursor on the entries; choosing one
    moves the cursor to its list, and plays the error sound where it lists nothing. Cancel goes back to the entries,
    then leaves.
  - **An entry is listed once its state reaches its Listed From**, in your database's order. Marked **`shows-locked`**,
    a category lists every entry in its place instead, those not yet known locked, classed `rpg-codex-locked`, as a
    numbered bestiary shows its gaps; choosing one plays the error sound. The sample's styles show `CodexMenu/Unknown`,
    `???`, in place of a locked row's title.
  - **What has not been read is marked** where its category has a Read In (RPGFramework.Core's README, *The codex*): a row
    whose entry was found, or moved on to another state, since its page was last read is classed `rpg-codex-unread`, and
    so is each category's entry while it holds one. The sample's styles show `CodexMenu/New` on the row and colour the
    category. Reading the page clears it, however it was come to: chosen, turned to, by a link, or opened on its own; the
    cursor passing over the row does not. A layout with no `CodexText` marks nothing.
  - **The list is a `ScrollView` named `Codex`**, with `Page` and `Pages`, paged as the Item menu's is, and labels named
    `Found` and `Total`: how many of the category's entries are known, of how many. The help line shows the category's
    entry's help.
  - **Each row has a layout of its own**, the **Codex Slot** on your Menu UI Provider: **`CodexTitle`**,
    **`CodexPicture`**, **`CodexState`**, what the entry's category calls its state now, such as a quest's `Done`, and
    **`CodexNumber`**, its place in its category, counting from 1, shown on a locked row too. The others are empty on
    a locked row.
  - **An entry's page** is the same elements placed in the Codex layout outside its list, which show the entry of the
    row the cursor is on, so a layout can put them beside the list, as the sample does. **`CodexText`** shows its text:
    each paragraph shown now, in order, classed `rpg-codex-paragraph`, in a scroll view of its own. A paragraph's text is
    a `MarkupLabel` (`rpg-codex-paragraph-text`), so it can colour a word or show a button. Its picture is above that
    (`rpg-codex-paragraph-picture`), a pixel to a unit in the sample's styles, or as wide as the text where that is less;
    a width or a height you give it sets the other.
  - **A paragraph that leads to another entry is a link**, classed `rpg-codex-link`, and `rpg-codex-link-chosen` while it
    is the one chosen. It shows only while the entry it leads to is known, so it appears by itself as that entry does.
  - **Choosing a known row reads it**: the cursor moves to the page's `CodexText`, the menu classed
    `rpg-codex-reading`, so a layout can show the page over the list in place of beside it, and the help line shows the
    key its `help` names (the sample's `CodexMenu/ReadHelp`). The page opens with its first link chosen, if that is in
    view. Up and Down go to the next link in view, or scroll a line where there is none, and a link scrolled out of view
    is no longer chosen; Left and Right turn to the known entry before or after, wrapping, passing over locked ones. Each
    but a scroll plays the cursor's sound. A layout with no `CodexText` reads nothing, and choosing a row plays the error
    sound.
  - **Confirm follows the chosen link**, as does a click on one, and Cancel goes back: to the page the last link was
    followed from, scrolled as it was, that link chosen, and so on back to the row the player began to read from, or the
    one last turned to. An entry of another category has that category listed. Where your layout lists no such category,
    the entry is shown on its own (below).
  - **Open it at an entry**, as a tutorial is taught: `OPEN_MENU Codex Shops` in a field's script, or, from another
    menu, `new MenuArgs(MenuIds.Codex, Fnv1a64.Hash("Shops"))` in `IMenuArgsStore` before you push it. The entry is
    **shown on its own**, the menu classed `rpg-codex-alone` as well as `rpg-codex-reading`, so a layout can hide its
    categories and its list, as the sample's styles do, and the help line shows the key the `CodexText`'s `alone-help`
    names, `CodexMenu/AloneHelp` in the sample, or its `help` without one. Left and Right do nothing, and Cancel leaves
    for wherever the codex was opened from. Confirm, with no link chosen, scrolls on, and leaves at the end.
  - **An entry a tutorial belongs to ends in a line that plays it**, *Show me how*, whose text is the key the
    `CodexText`'s `show-me-how` names, `CodexMenu/ShowMeHow` in the sample. It is chosen and followed as a link is, and
    the page is there again, where it was, once the tutorial is over (*A tutorial that plays the menus*).
    **It is known from then on**: opening an entry raises it to its Listed From, so the player finds it in its category
    later, and a script asks its state to teach it only once:

    ```
    GET_CODEX_STATE Shops $ShopsTaught
    IF_BYTE $ShopsTaught == 0
        OPEN_MENU Codex Shops
    END_IF
    ```

  - **Open it at a category** the same way, `OPEN_MENU Codex Tutorials`: it is the one listed first, the cursor on its
    entry. The layout must have an entry for it.
  - **Anything else is an element of your own** implementing `ICodexSlotElement`, whose `Show` is handed a
    `CodexRow` — the entry, its state, its number and its paragraphs shown now — and the codex, so a bestiary can show a
    turning model in place of a picture, and whose `ShowLocked` is handed only the number, for a place not yet known. In a
    row or on the page. The codex lets a paragraph's picture go as its page is left, so keep none past the next `Show`.
- **Save** and **Load**: one list of save slots, each previewed without loading it, newest first. Save also offers a
  new slot. **Autosaves are in Load alone**, by date among the player's saves, and can be deleted there; Save leaves them
  out, as the game writes over them itself. Overwriting or deleting a save asks first, with No selected. A save made by a newer version of the game, or
  a damaged one, is listed and marked, and can't be loaded.
  - **A save or a delete that fails**, on a full disk say, plays the error sound and asks whether to try again, for as long
    as the player likes, the old save and the list as they were. Your layout holds each question, in a label of its own:
    `OverwriteQuestionLabel`, `DeleteQuestionLabel`, `TryAgainQuestionLabel` and `DeleteTryAgainQuestionLabel`. The last two
    are long, so the sample's stylesheet wraps them.
  - **There are 256 slots.** With every one used, New Save plays the error sound; the player can still save over one or
    delete one.
  - **Each slot has a layout of its own**, the **Save Slot** on your Menu UI Provider. The sample's shows the
    location, the play time, the money and its name, whether it is an autosave, and when it was saved.
  - **Show any saved value by naming its variable** in the layout, as your variable map lists it: `Money`, `Items[3]`,
    `Roster[0].Level`, or `Hero.Level` for a single record. **`SaveSlotNumber`** shows a number, **`SaveSlotPlayTime`** hours and minutes,
    **`SaveSlotText`** a text by its localisation key's hash, such as `LocationName`, naming the sheet it is in, and
    **`SaveSlotDate`** when it was saved, in the game's language. Fixed text is a label with a `StaticLocalisedText` —
    what your money is called, say, `Generic/Money` reading "Gold" or "Dollars". What is inside a
    **`SaveSlotShownWhen`** shows only for a damaged save, or only for a newer one, as its `problem` says — the
    sample's holds the text saying so — what is inside a **`SaveSlotAutosave`** shows only for an autosave, and what is
    inside a **`SaveSlotDetails`** is hidden for a damaged save.
  - **Anything else is an element of your own** implementing `ISaveSlotElement`, which is handed each save to show.
- **The party, in any layout** — the party menu's, a save slot's, a menu of your own: a **`PartyMember`** shows one slot
  of the party, its `place` 0 the first, hidden while the slot is empty, from the playthrough in a menu and from the
  save in a slot. Marked **`joined`**, its `place` counts instead everyone who has joined, in or out of the party, in
  roster order, read from each record's `Joined`, so one for each record shows the whole roster — but for somebody in another
  party, in a game with several — and marked **`reserve`**, it
  counts those who have joined and are in no party, in roster order, as party select's reserve does. Inside it, **`PartyMemberPortrait`** and **`PartyMemberName`** (naming the sheet your characters'
  names are in, as `Characters`) show the member as your Character Database defines them, or by the name the player chose
  for them, and **`PartyMemberNumber`**
  any field of their `Roster` record, as scripts name it — `Level`, `Hp`, `Stats[2]`. **`PartyMemberEquipment`** shows
  the name of what they wear in its `equip-slot`, naming the sheet your pieces' names are in, as `Equipment`, in the
  Status and Equip menus, which load your Equipment Database. **`PartyMemberStatuses`** shows an icon for each status they
  have, in your Status Database's order, with its name beside it once `sheet` names the sheet the names are in, as `Statuses`;
  nothing for someone well. Inside a `ChosenMember`, or the Shop menu's
  `PartyMember`s, **`PartyMemberNumberChange`** shows a field as the piece tried on would make it, and is classed `rpg-raised` or `rpg-lowered` when
  that differs from now — lit in `Menus.uss`; beside a `PartyMemberNumber` of the same field it shows the change. An element of your own, such as a
  bar of HP against its maximum, implements `IPartyMemberElement` — on UI Toolkit's own `ProgressBar`, for a bar:

  ```csharp
  [UxmlElement]
  public sealed partial class HpBar : ProgressBar, IPartyMemberElement
  {
      void IPartyMemberElement.Show(SavePreview values, int record, CharacterDefinition character, ILocalisationService localisation)
      {
          string maxHp = VariablePath.Field("Roster", record, "MaxHp");
          string hp    = VariablePath.Field("Roster", record, "Hp");

          highValue = record < 0 ? 1f : (float)values.ReadNumber(maxHp);
          value     = record < 0 ? 0f : (float)values.ReadNumber(hp);
      }
  }
  ```

  A level your game works out rather than saves cannot be read from a save, so write the first member's into a field of its
  own as you save. The sample's slot shows the party's portraits and the name of the first.
- **A member is coloured by how they are**, in every menu and save slot showing one, as `PartyMember` and `ChosenMember` give
  themselves a style class for each of these that holds:

  | Class | When | In `Menus.uss` |
  | --- | --- | --- |
  | `rpg-low-hp` | their HP is below a quarter of its maximum | yellow |
  | `rpg-has-status` | they have a status | blue |
  | `rpg-knocked-out` | their HP is 0 | grey |

  The later rule wins where two hold. Reorder the rules, colour the numbers alone, dim the portrait, or delete them. HP is read
  from the `Roster`'s `Hp` and `MaxHp`, so a game that works its maximum out as it is asked has no low HP to show.

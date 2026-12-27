using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;
using Unity.Mathematics;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The Magic menu: a party member's spells, a row a place of their list as the game's provider holds it, opened on
    /// the member the party menu's entry chose and moving to the previous or next member of the party, and of the reserve
    /// after it where the layout includes it, the cursor kept on each member's place while it is open. A spell is cast on
    /// whom it targets, the caster paying as the provider says. The spell database is loaded as it opens.
    /// </summary>
    internal sealed class MagicMenu : Menu<IMagicMenuUI>, IMagicMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly ISpellDatabaseLoader m_SpellsLoader;
        private readonly ISpellProvider       m_Provider;
        private readonly ISpellCastService    m_CastService;
        private readonly IPartyStore          m_PartyStore;
        private readonly ISaveDataService     m_SaveDataService;

        private ISpellDatabase m_Spells;
        private MemberOrder    m_Order;

        // The member shown, by their place in the order.
        private int m_Member;

        // The place in the list the cursor was last on, by roster record.
        private int[] m_Cursors;

        // Whether the member can cast each place's spell now, by place.
        private bool[] m_Castable;

        // The spell a member is being chosen for, and its place; null and -1 for none.
        private SpellDefinition m_Casting;
        private int             m_CastingPlace;

        public MagicMenu(IMagicMenuUI         magicMenuUI,
                         IInputRouter         inputRouter,
                         IMenuModule          menuModule,
                         ISfxPlayer           sfxPlayer,
                         ISystemSoundConfig   systemSounds,
                         IVariableMap         variableMap,
                         IMemoryService       memoryService,
                         IChosenMemberStore   chosenMember,
                         ISpellDatabaseLoader spellsLoader,
                         ISpellProvider       provider,
                         ISpellCastService    castService,
                         IPartyStore          partyStore,
                         ISaveDataService     saveDataService) : base(magicMenuUI,
                                                                      inputRouter,
                                                                      menuModule,
                                                                      sfxPlayer,
                                                                      systemSounds,
                                                                      variableMap,
                                                                      memoryService,
                                                                      chosenMember)
        {
            m_SpellsLoader    = spellsLoader;
            m_Provider        = provider;
            m_CastService     = castService;
            m_PartyStore      = partyStore;
            m_SaveDataService = saveDataService;
            m_Spells          = null;
            m_Order           = null;
            m_Member          = 0;
            m_Cursors         = Array.Empty<int>();
            m_Castable        = Array.Empty<bool>();
            m_Casting         = null;
            m_CastingPlace    = -1;

            m_MenuUI.OnEntriesFound += OnEntriesFound;
            m_MenuUI.OnPlaceChosen  += OnPlaceChosen;
        }

        // Before the UI enters, which loads the sheets the database names with its layout's, and makes a row for each place
        // of the longest list.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
            m_Spells = await m_SpellsLoader.LoadAsync();

            m_MenuUI.SetSpells(m_Provider, m_Spells, MostPlaces());

            await base.OnEnterAsync(args);
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                PlaySound(m_SystemSounds.Cancel);
                m_MenuModule.PopMenu().FireAndForget();
            }
            else if ((action == MenuActions.PreviousMember || action == MenuActions.NextMember) && m_Order.Count > 1)
            {
                KeepCursor();

                m_Member = action == MenuActions.NextMember ? m_Order.Next(m_Member) : m_Order.Previous(m_Member);

                PlaySound(m_SystemSounds.Cursor);
                ShowMember();
                FocusCursor();
            }

            return true;
        }

        // Before the UI shows: it opens on the member the entry chose, or the first, on the first place.
        private void OnEntriesFound()
        {
            m_Order   = new MemberOrder(m_PartyStore, m_MenuUI.IncludesReserve);
            m_Cursors = new int[m_PartyStore.RosterSize];

            int chosen = m_Order.PlaceOf(m_ChosenMember.Record);

            m_Member = chosen < 0 ? 0 : chosen;

            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());
            ShowMember();
        }

        // An empty place, or a spell the member cannot cast now, is refused; a spell with no target is cast at once; any
        // other opens the choice of whom, on the first member it would change where it finds its target.
        private void OnPlaceChosen(int place)
        {
            if (ChoosingMembers)
            {
                return;
            }

            int caster = Caster;

            if (!m_Castable[place] || !m_Spells.TryGetDefinition(m_Provider.GetSpell(caster, place), out SpellDefinition spell))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            if (spell.Target == ItemTarget.None)
            {
                Cast(spell, place, Array.Empty<int>());
                return;
            }

            if (!m_MenuUI.ShowsAMember)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Casting      = spell;
            m_CastingPlace = place;

            ChooseMembers(spell.Target == ItemTarget.All, spell.FindsTarget ? FirstChanged(spell, caster) : -1);
        }

        protected override void OnMembersChosen(int[] records)
        {
            Cast(m_Casting, m_CastingPlace, records);
        }

        // Changing no one is refused, the cursor staying where it is. Otherwise the caster pays and the effect's sound
        // plays; an outcome leaves the menu, and else the list and the party show what changed, the cursor staying on the
        // member while the caster can still cast the spell there, or going back to the list. Either way the spell says what
        // came of it, where it has the words.
        private void Cast(SpellDefinition spell, int place, int[] records)
        {
            int             caster = Caster;
            SpellCastResult result = m_CastService.Cast(spell, caster, place, records);
            int             castOn = spell.Target == ItemTarget.One ? records[0] : -1;

            if (!result.Cast)
            {
                PlaySound(m_SystemSounds.Error);
                ShowNotice(spell.NoEffectTextKey, castOn, result.FirstAmount, result.SecondAmount, null);
                return;
            }

            ulong sound = m_Spells.GetEffectSound(spell.Effect);

            PlaySound(sound != 0 ? sound : m_SystemSounds.Confirm);

            if (result.Outcome != 0)
            {
                m_MenuModule.LeaveUncovered(result.Outcome).FireAndForget();
                return;
            }

            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());
            ShowMember();

            if (spell.Target == ItemTarget.None || !CanCastAgain(spell, place))
            {
                EndMemberChoice();

                m_Cursors[caster] = place;
                FocusCursor();
            }

            ShowNotice(spell.UsedTextKey, castOn, result.FirstAmount, result.SecondAmount, null);
        }

        // Whether the caster can cast the spell again from its place, the place still holding it.
        private bool CanCastAgain(SpellDefinition spell, int place)
        {
            return place < m_Castable.Length && m_Castable[place] && m_Provider.GetSpell(Caster, place) == spell.Spell;
        }

        // The first member shown whom the spell would change; -1 for none, the cursor then starting on the first.
        private int FirstChanged(SpellDefinition spell, int caster)
        {
            int[] records = m_MenuUI.GetShownRecords();

            for (int i = 0; i < records.Length; i++)
            {
                if (m_CastService.Changes(spell, caster, records[i]))
                {
                    return records[i];
                }
            }

            return -1;
        }

        // The member's places as the provider holds them now, greying what they cannot cast.
        private void ShowMember()
        {
            int caster = Caster;
            int places = caster >= 0 ? m_Provider.GetPlaceCount(caster) : 0;

            if (m_Castable.Length != places)
            {
                m_Castable = new bool[places];
            }

            for (int place = 0; place < places; place++)
            {
                m_Castable[place] = m_Spells.TryGetDefinition(m_Provider.GetSpell(caster, place), out SpellDefinition spell) &&
                                    m_CastService.CanCastInMenu(spell, caster, place);
            }

            m_MenuUI.ShowMember(caster, m_Castable);
        }

        private void KeepCursor()
        {
            int place = m_MenuUI.FocusedPlace;

            if (place >= 0)
            {
                m_Cursors[Caster] = place;
            }
        }

        // The place the cursor was last on for the member, or the last of a list grown shorter; nowhere for an empty one.
        private void FocusCursor()
        {
            if (m_Castable.Length > 0)
            {
                m_MenuUI.FocusPlace(math.min(m_Cursors[Caster], m_Castable.Length - 1));
            }
        }

        // The roster record of the member shown; -1 with nobody in the party.
        private int Caster => m_Order.Count > 0 ? m_Order.RecordAt(m_Member) : -1;

        private int MostPlaces()
        {
            int most = 0;

            for (int record = 0; record < m_PartyStore.RosterSize; record++)
            {
                most = math.max(most, m_Provider.GetPlaceCount(record));
            }

            return most;
        }
    }
}

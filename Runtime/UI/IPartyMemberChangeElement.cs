using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// An element showing something of a member as a change tried would leave them, beside how they are: inside the Equip
    /// menu's <see cref="ChosenMember" />, or a <see cref="PartyMember" /> of the Shop menu's. No other menu tries one.
    /// </summary>
    internal interface IPartyMemberChangeElement
    {
        /// <summary>
        /// Shows roster record <paramref name="record" /> of <paramref name="values" />, -1 for none, as
        /// <paramref name="trial" /> has them: null for no change tried.
        /// </summary>
        void Show(SavePreview values, SavePreview trial, int record, ILocalisationService localisation);
    }
}

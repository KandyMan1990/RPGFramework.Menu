using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// An element inside a <see cref="ChosenMember" /> that shows something of the member as a change tried would leave
    /// them, beside how they are: the Equip menu's preview. A <see cref="PartyMember" /> is never shown a change.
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

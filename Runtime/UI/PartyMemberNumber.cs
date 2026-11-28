using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// A number the member's record holds, a field of the game's such as their level, written as the game's language
    /// writes numbers; empty for an empty slot.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMemberNumber : Label, IPartyMemberElement
    {
        /// <summary>The field of the member's <c>Roster</c> record shown, as scripts name it: <c>Level</c>, <c>Stats[2]</c>.</summary>
        [UxmlAttribute]
        public string Field { get; set; }

        void IPartyMemberElement.Show(SavePreview values, int record, CharacterDefinition character, ILocalisationService localisation)
        {
            if (record < 0)
            {
                text = string.Empty;
                return;
            }

            double number = values.ReadNumber(PartyPaths.RosterField(record, Field));

            text = MenuFormat.Number(number, localisation);
        }
    }
}

using RPGFramework.Localisation;
using RPGFramework.Menu.Spoils;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The money a battle gave that is still to count, running down as the party gets it, on a <see cref="SpoilsPage" />.</summary>
    [UxmlElement]
    public sealed partial class SpoilsMoney : Label
    {
        internal void Show(ISpoilsTally tally, ILocalisationService localisation)
        {
            text = MenuFormat.Number(tally.MoneyLeft, localisation);
        }
    }
}

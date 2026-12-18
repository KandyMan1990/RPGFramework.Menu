using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The entry's place in its category, counting from 1, written as the game's language writes numbers, shown for an
    /// entry not yet known too, as a numbered bestiary shows its gaps; empty for a row listing nothing.
    /// </summary>
    [UxmlElement]
    public sealed partial class CodexNumber : Label, ICodexSlotElement
    {
        void ICodexSlotElement.Show(CodexEntryDefinition entry, byte state, int number, ICodexDatabase codex, ILocalisationService localisation)
        {
            text = MenuFormat.Number(number, localisation);
        }

        void ICodexSlotElement.ShowLocked(int number, ILocalisationService localisation)
        {
            text = MenuFormat.Number(number, localisation);
        }
    }
}

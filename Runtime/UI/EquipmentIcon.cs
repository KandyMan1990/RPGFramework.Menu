using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The icon of the piece's kind, as its database gives it; none for nothing worn.</summary>
    [UxmlElement]
    public sealed partial class EquipmentIcon : Image, IEquipmentElement
    {
        void IEquipmentElement.Show(EquipmentDefinition piece, int count, IEquipmentDatabase equipment, ILocalisationService localisation)
        {
            sprite = piece == null ? null : equipment.GetKindIcon(piece.Kind);
        }
    }
}

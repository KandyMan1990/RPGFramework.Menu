using System;
using RPGFramework.Hashing;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// An Item menu's entry listing only some of the party's items, by the kinds the game's item database declares:
    /// <see cref="Kinds" /> lists only the slots holding those, packed with no blank rows, and <see cref="ExceptKinds" />
    /// every other slot, empty ones as blank rows, so Rearrange can still move an item into a gap. Naming neither, it
    /// lists every slot, as a <see cref="MenuEntry" /> does.
    /// </summary>
    [UxmlElement]
    public sealed partial class ItemMenuEntry : MenuEntry
    {
        /// <summary>
        /// The kinds whose items alone it lists — comma-separated in the layout, <c>Key</c>; none for every kind. Named
        /// with <see cref="ExceptKinds" />, these are listed.
        /// </summary>
        [UxmlAttribute, DeclaredItemKind]
        public string[] Kinds { get; set; }

        /// <summary>The kinds whose items it leaves out, listing every other slot; none to leave none out.</summary>
        [UxmlAttribute, DeclaredItemKind]
        public string[] ExceptKinds { get; set; }

        internal ItemListKinds ToListKinds()
        {
            bool     only  = Kinds != null && Kinds.Length > 0;
            string[] names = only ? Kinds : ExceptKinds ?? Array.Empty<string>();
            ulong[]  kinds = new ulong[names.Length];

            for (int i = 0; i < names.Length; i++)
            {
                kinds[i] = Fnv1a64.Hash(names[i]);
            }

            return new ItemListKinds(kinds, only);
        }
    }
}

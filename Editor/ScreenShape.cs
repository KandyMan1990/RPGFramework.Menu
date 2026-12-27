using UnityEngine;

namespace RPGFramework.Menu.Editor
{
    /// <summary>A shape of screen a menu's layout is laid out at, by the name an author knows it by.</summary>
    internal sealed class ScreenShape
    {
        internal ScreenShape(string name, int width, int height)
        {
            Name = name;
            Size = new Vector2Int(width, height);
        }

        internal string     Name { get; }
        internal Vector2Int Size { get; }

        /// <summary>The shapes of a television, a handheld, an old monitor and an ultrawide one.</summary>
        internal static ScreenShape[] CreateAll()
        {
            return new[]
                   {
                       new ScreenShape("16:9",  1920, 1080),
                       new ScreenShape("16:10", 1280, 800),
                       new ScreenShape("4:3",   1024, 768),
                       new ScreenShape("21:9",  2560, 1080)
                   };
        }
    }
}

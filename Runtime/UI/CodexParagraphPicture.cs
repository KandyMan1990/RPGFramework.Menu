using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// A codex paragraph's picture, a pixel to a unit or smaller where there is no room for it, always in its own shape; a
    /// width or a height its style gives it sets the other.
    /// </summary>
    internal sealed class CodexParagraphPicture : Image
    {
        // Image itself gives its height whatever width it is held to, and aspect-ratio ignores a max-width.
        protected override Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode)
        {
            if (sprite == null)
            {
                return Vector2.zero;
            }

            Vector2 size  = sprite.rect.size;
            float   scale = 1f;

            if (widthMode == MeasureMode.Exactly)
            {
                scale = desiredWidth / size.x;
            }
            else if (heightMode == MeasureMode.Exactly)
            {
                scale = desiredHeight / size.y;
            }

            if (widthMode == MeasureMode.AtMost)
            {
                scale = math.min(scale, desiredWidth / size.x);
            }

            if (heightMode == MeasureMode.AtMost)
            {
                scale = math.min(scale, desiredHeight / size.y);
            }

            return size * scale;
        }
    }
}

using UnityEditor;
using UnityEngine;

namespace CustomUtility
{
    public static class SpriteRendererExtensions
    {
        /// <summary>
        /// Sets the adaptive mode threshold of a SpriteRenderer instance using float values via <see cref="SpriteRenderer.adaptiveModeThreshold" />.
        /// Allows you to control sprite rendering adaptation programmatically, which is useful for quality optimization.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="adaptiveModeThreshold">The new adaptive mode threshold value (higher = less aggressive)</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithAdaptiveModeThreshold(this SpriteRenderer instance,
            float adaptiveModeThreshold)
        {
            instance.adaptiveModeThreshold = adaptiveModeThreshold;
            return instance;
        }

        /// <summary>
        /// Sets the color of a SpriteRenderer instance using Color values via <see cref="SpriteRenderer.color" />.
        /// Allows you to define sprite color programmatically, which is useful for custom rendering customization.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="color">The new color value (RGBA)</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithColor(this SpriteRenderer instance, Color color)
        {
            instance.color = color;
            return instance;
        }

        /// <summary>
        /// Sets the draw mode of a SpriteRenderer instance using SpriteDrawMode enum values via <see cref="SpriteRenderer.drawMode" />.
        /// Allows you to control rendering behavior programmatically, which is useful for tile-based sprite rendering.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="drawMode">The new draw mode (Tile, Single, or Tiled)</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithDrawMode(this SpriteRenderer instance, SpriteDrawMode drawMode)
        {
            instance.drawMode = drawMode;
            return instance;
        }

        /// <summary>
        /// Sets the horizontal flip state of a SpriteRenderer instance using boolean values via <see cref="SpriteRenderer.flipX" />.
        /// Allows you to control sprite mirroring programmatically, which is useful for direction-based rendering.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="FlipX">If true, the sprite is horizontally flipped; if false, it's normal.</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithFlipX(this SpriteRenderer instance, bool FlipX)
        {
            instance.flipX = FlipX;
            return instance;
        }

        /// <summary>
        /// Sets the vertical flip state of a SpriteRenderer instance using boolean values via <see cref="SpriteRenderer.flipY" />.
        /// Allows you to control sprite mirroring programmatically, which is useful for up-down rendering adjustments.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="FlipY">If true, the sprite is vertically flipped; if false, it's normal.</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithFlipY(this SpriteRenderer instance, bool FlipY)
        {
            instance.flipY = FlipY;
            return instance;
        }

        /// <summary>
        /// Sets the mask interaction mode of a SpriteRenderer instance using SpriteMaskInteraction enum values via <see cref="SpriteRenderer.maskInteraction" />.
        /// Allows you to control sprite masking behavior programmatically, which is useful for UI layer management.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="maskInteraction">The new mask interaction mode (None or Block)</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithMaskInteraction(this SpriteRenderer instance,
            SpriteMaskInteraction maskInteraction)
        {
            instance.maskInteraction = maskInteraction;
            return instance;
        }

        /// <summary>
        /// Sets the sprite size of a SpriteRenderer instance using Vector2 values via <see cref="SpriteRenderer.size" />.
        /// Allows you to define sprite dimensions programmatically, which is useful for custom sizing control.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="size">The new size value (x = width, y = height)</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithSize(this SpriteRenderer instance, Vector2 size)
        {
            instance.size = size;
            return instance;
        }

        /// <summary>
        /// Sets the sprite of a SpriteRenderer instance using Sprite reference via <see cref="SpriteRenderer.sprite" />.
        /// Allows you to assign sprite configuration programmatically, which is useful for rendering customization.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="sprite">The new Sprite to use or null to remove the sprite</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithSprite(this SpriteRenderer instance, Sprite sprite)
        {
            instance.sprite = sprite;
            return instance;
        }

        /// <summary>
        /// Sets the sprite sort point of a SpriteRenderer instance using SpriteSortPoint enum values via <see cref="SpriteRenderer.spriteSortPoint" />.
        /// Allows you to control sprite sorting behavior programmatically, which is useful for depth management.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="spriteSortPoint">The new sort point mode (Bottom, Center, or Top)</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithSpriteSortPoint(this SpriteRenderer instance, SpriteSortPoint spriteSortPoint)
        {
            instance.spriteSortPoint = spriteSortPoint;
            return instance;
        }

        /// <summary>
        /// Sets the tile mode of a SpriteRenderer instance using SpriteTileMode enum values via <see cref="SpriteRenderer.tileMode" />.
        /// Allows you to control tiling behavior programmatically, which is useful for texture optimization.
        /// </summary>
        /// <param name="instance">The SpriteRenderer instance to modify</param>
        /// <param name="tileMode">The new tile mode (Off or On)</param>
        /// <returns>The modified SpriteRenderer for fluent method chaining (builder pattern)</returns>
        public static SpriteRenderer WithTileMode(this SpriteRenderer instance, SpriteTileMode tileMode)
        {
            instance.tileMode = tileMode;
            return instance;
        }
    }
}
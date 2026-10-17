using Microsoft.Xna.Framework;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;

namespace Game_2_Breakout.Objects;


/// <summary>
/// Creates the block for the breakout game.
/// </summary>
/// <param name="sprite">The sprite the block will use</param>
internal class Blocks(Sprite sprite)
{
    // Sprite.
    private Sprite _sprite = sprite;

    /// <summary>
    /// The position of the block.
    /// </summary>
    public Vector2 Position { get; set; }
    

    public void Initialize()
    {
        // Scale the sprite up.
        _sprite.Scale = new Vector2(10, 10);
    }

    public void RemoveBlock()
    {
        // Just teleports the block away.
        Position = new Vector2(900, 900); // Learn proper removal.
    }

    public Rectangle GetBounds()
    {
        // Create a new rect at the current location.
        Rectangle collision = new(
            (int)Position.X,
            (int)Position.Y,
            (int)_sprite.Width, //- 40, // -40 because the width is large.
            (int)_sprite.Height);

        return collision;
    }

    public void Draw()
    {

        _sprite.Draw(Core.SpriteBatch, Position);
        //Core.SpriteBatch.Draw(_sprite.Region.Texture, GetBounds(), Color.Red);

    }
}

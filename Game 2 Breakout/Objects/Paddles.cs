using Microsoft.Xna.Framework;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;

namespace Game_2_Breakout.Objects;


/// <summary>
/// Creates a paddle for the Breakout game.
/// </summary>
/// <param name="sprite">The sprite the paddle will use.</param>
internal class Paddle(Sprite sprite)
{
    // Paddle sprite.
    private Sprite _sprite = sprite;

    // Paddle controller. 
    private GameController _controller = new();

    // Position and movement speed.
    public Vector2 position;
    private readonly float movementSpeed = 5.0f;

    private Vector2 paddleSize;

    public void Initialize()
    {
        _sprite.CenterOrigin();
        _sprite.Scale = new Vector2(5.0f, 20.0f);
        _sprite.Rotation = 1.5708f; // Rotates it on its side. Fairly weird value however.

        paddleSize = new Vector2(470, 150);
    }

    public void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        Vector2 newPosition = Vector2.Zero;

        // Def a better way to do this in the future.
        
        if (_controller.MovementLeft())
        {
            newPosition = -Vector2.UnitX;
        }
        if (_controller.MovementRight())
        {
            newPosition = Vector2.UnitX;
        }
        
        // Update position.
        position += newPosition * movementSpeed;
    }
    
    public Rectangle GetBounds()
    {
        // Create a new rect at the current location.
        Rectangle collision = new(
            (int)position.X - 230,
            (int)position.Y - 40,
            (int)paddleSize.X, //- 40, // -40 because the width is large.
            (int)paddleSize.Y);

        return collision;
    }
    
    public void Draw(TextureRegion debugTexture = null)
    { 
        // Draw the sprite at its current position.
        _sprite.Draw(Core.SpriteBatch, position);
        //Core.SpriteBatch.Draw(_sprite.Region.Texture, GetBounds(), Color.Red);

    }
}

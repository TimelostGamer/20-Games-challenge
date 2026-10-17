using Microsoft.Xna.Framework;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;

namespace Game_1_Pong.Objects;


/// <summary>
/// Creates a paddle for the Pong game.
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

    // Player number.
    public int playerNumber;

    public void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        Vector2 newPosition = Vector2.Zero;

        // Def a better way to do this in the future.
        if (playerNumber == 1)
        {
            if (_controller.P1MovementUp())
            {
                newPosition = -Vector2.UnitY;
            }
            if (_controller.P1MovementDown())
            {
                newPosition = Vector2.UnitY;
            }
        }
        else if (playerNumber == 2)
        {
            if (_controller.P2MovementUp())
            {
                newPosition = -Vector2.UnitY;
            }
            if (_controller.P2MovementDown())
            {
                newPosition = Vector2.UnitY;
            }
        }

        // Update position.
        position += newPosition * movementSpeed;
    }
    
    public Rectangle GetBounds()
    {
        // Create a new rect at the current location.
        Rectangle _collision = new(
            (int)(position.X),
            (int)(position.Y),
            (int)_sprite.Width - 40, // -40 because the width is large.
            (int)_sprite.Height);

        return _collision;
    }

    // Was going to see if it was possible to draw the collision. still dk.
    public void Draw(TextureRegion debugTexture = null)
    {
        // Draw the sprite at its current position.
        _sprite.Draw(Core.SpriteBatch, position);
        Core.SpriteBatch.Draw(_sprite.Region.Texture, GetBounds(), Color.Red);

        //if (debugTexture != null)
        {
            
           // _collision.Draw(Core.SpriteBatch, debugTexture, GetBounds());
        }
    }
}

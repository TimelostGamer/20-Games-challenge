using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using System;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;

namespace Game_2_Breakout.Objects;


/// <summary>
/// Creates a ball for the Breakout game.
/// </summary>
/// <param name="sprite">The sprite the ball will use.</param>
internal class Ball(Sprite sprite)
{
    // Ball sprite.
    private Sprite _ballSprite = sprite;

    //Ball position, speed and velocity.
    public Vector2 position;
    private float _ballSpeed = 10.0f;
    public Vector2 _velocity;

    // Bounce sfx.
    private SoundEffect _bounceSound;

    public void Initialize(ContentManager content)
    {
        _bounceSound = content.Load<SoundEffect>("Sounds/ui");
        _ballSprite.Scale = new Vector2(9f, 9f);
        _ballSprite.CenterOrigin();
        _velocity = new Vector2((float)Random.Shared.NextDouble(), 1);
    }

    public void Update()
    {
        // Update position and rotation.
        position += _velocity * _ballSpeed;
        _ballSprite.Rotation += 0.01f;
    }

    public Rectangle GetBounds()
    {
        // Creates a new rect at its current position.
        Rectangle collision = new(
            (int)position.X - 40, // Setting it - 40 solved the offset???
            (int)position.Y - 40,
            (int)_ballSprite.Width,
            (int)_ballSprite.Height);
        
        return collision;
    }

    public void Bounce(Vector2 normal)
    {
        if (normal != Vector2.Zero)
        {
            // Bounce the ball.
            normal.Normalize();
            _velocity = Vector2.Reflect(_velocity, normal);

            // Play sound.
            Core.Audio.PlaySoundEffect(_bounceSound);
        }
    }

    public void Draw()
    {
        _ballSprite.Draw(Core.SpriteBatch, position);
        //Core.SpriteBatch.Draw(_ballSprite.Region.Texture, GetBounds(), Color.Red);
    }
}

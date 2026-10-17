using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;

namespace Game_1_Pong.Objects;


/// <summary>
/// Creates a ball for the pong game.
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
        _bounceSound = content.Load<SoundEffect>("Sounds/Bounce");
        _ballSprite.CenterOrigin();
    }

    public void Update()
    {
        // Update position and rotation.
        position += _velocity;
        _ballSprite.Rotation += 0.01f;
    }

    public Rectangle GetBounds()
    {
        // Creates a new rect at its current position.
        Rectangle _collision = new(
            (int)position.X,
            (int)position.Y,
            (int)_ballSprite.Width,
            (int)_ballSprite.Height);

        return _collision;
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

    public void RandomizeVelocity()
    {
        // Generate a random angle.
        float angle = (float)(Random.Shared.NextDouble() * MathHelper.TwoPi);

        // Convert angle to a direction vector.
        float x = (float)Math.Cos(angle);
        float y = (float)Math.Sin(angle);
        Vector2 direction = new Vector2(x, y);

        // Increase ball speed.
        _ballSpeed += 1f;

        // Multiply the direction vector by the movement speed.
        _velocity = direction * _ballSpeed;
        _velocity.X *= 2; // bandaid solution to fix cases where it would have very little horizontal movement.
                          // Clamping it doesn't work for some reason, though wouldn't fix it anyways.
    }


    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        _ballSprite.Draw(spriteBatch, position);
        Core.SpriteBatch.Draw(_ballSprite.Region.Texture, GetBounds(), Color.Red);
    }
}

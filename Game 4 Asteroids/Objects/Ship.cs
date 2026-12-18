using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe.Objects;

namespace Game_4_Asteroids.Objects;


internal class Ship : Entity
{

    private Controller _controller;

    public EventHandler ShootBullet;

    public float MovementSpeed { get; set; }

    public Vector2 ForwardVec { get; private set; }


    public override void Initialize()
    {
        base.Initialize();

        _controller = new();

        Sprite.Scale = new Vector2(8, 8);

        MovementSpeed = 5;

        Sprite.CenterOrigin();
    }

    public override void Update(GameTime gameTime)
    {
        HandleInput();

        ForwardVec = Vector2.Transform(
                -Vector2.UnitY, Matrix.CreateRotationZ(Sprite.Rotation));

    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        Sprite.Draw(spriteBatch, Position);
        //spriteBatch.Draw(Sprite.Region.Texture, GetBounds(), Color.Red);
    }


    private void HandleInput()
    {
        if (_controller != null)
        {
            if (_controller.MovementLeft())
            {
                Sprite.Rotation -= 0.1f;
            }
            if (_controller.MovementRight())
            {
                Sprite.Rotation += 0.1f;
            }
        }
        if (_controller.Action())
        {
            ShootBullet(this, EventArgs.Empty);
        }
        if (_controller.Boost())
        {
            // Update Position.
            Position += ForwardVec * MovementSpeed;
        }
    }

    public Rectangle GetBounds()
    {
        Rectangle bounds = new((int)Position.X - 38, (int)Position.Y - 35,
            (int)Sprite.Width - 10, (int)Sprite.Height - 10);

        return bounds;
    }
}

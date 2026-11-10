using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe.Graphics;

namespace Game_3_Space_Invaders.Objects;


internal class PlayerShip
{
    private Controller _playerController;

    public event EventHandler OnShootBullet;

    public Sprite ShipSprite { get; private set; }

    public Vector2 Position { get; set; }

    public int MovementSpeed { get; set; }

    
    public void Initialize(Texture2D sprite)
    {
        ShipSprite = new(new TextureRegion(sprite, 0, 0, 11, 11));
        ShipSprite.Scale = new Vector2(8, 8);
        _playerController = new();

        MovementSpeed = 8;
    }

    public void Update()
    {
        HandleInput();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        ShipSprite.Draw(spriteBatch, Position);
        //spriteBatch.Draw(ShipSprite.Region.Texture, GetBounds(), Color.Red);
    }
    
    private void HandleInput()
    {
        if (_playerController != null)
        {
            Vector2 newPosition = Vector2.Zero;

            if (_playerController.MovementLeft())
            {
                newPosition = -Vector2.UnitX;
            }
            if (_playerController.MovementRight())
            {
                newPosition = Vector2.UnitX;
            }

            // Update position.
            Position += newPosition * MovementSpeed;
        }
        if (_playerController.Action())
        {
            ShootBullet();
        }
    }
    
    private void ShootBullet()
    {
        // Launch event.
        OnShootBullet(this, EventArgs.Empty);
    }
    
    public Rectangle GetBounds()
    {
        Rectangle bounds = new((int)Position.X, (int)Position.Y, 
            (int)ShipSprite.Width, (int)ShipSprite.Height);

        return bounds;
    }
}

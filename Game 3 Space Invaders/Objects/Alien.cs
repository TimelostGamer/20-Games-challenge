
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe.Graphics;

namespace Game_3_Space_Invaders.Objects;


internal class Alien : IDisposable
{
    private bool disposedValue;

    public event EventHandler ShootAlienBullet;

    public Sprite AlienSprite { get; private set; }

    public Vector2 Position { get; set; }

    public int Speed { get; set; }

    public bool Direction { get; set; }


    public void Initialize(Texture2D texture)
    {
        AlienSprite = new(new TextureRegion(texture, 0, 0, 9, 9));
        AlienSprite.Scale = new Vector2(10, 10);
        AlienSprite.CenterOrigin();

        Speed = Random.Shared.Next(6, 15);
        Direction = Random.Shared.Next(2) == 1;
    }

    public void Update(Rectangle screenBounds)
    {
        if (Direction)
        {
            Position += Vector2.UnitX * Speed;
        }
        else
        {
            Position -= Vector2.UnitX * Speed;
        }

        if (Position.X > screenBounds.Right)
        {
            Position += new Vector2(0, 20);
            Direction = false;
        }
        else if (Position.X < screenBounds.Left)
        {
            Position += new Vector2(0, 20);
            Direction = true;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        AlienSprite.Draw(spriteBatch, Position);
        //spriteBatch.Draw(AlienSprite.Region.Texture, GetBounds(), Color.Red);
    }

    public Rectangle GetBounds()
    {
        Rectangle bounds = new((int)Position.X, (int)Position.Y, 
            (int)AlienSprite.Width, (int)AlienSprite.Height);

        return bounds;
    }

    // Idisposable implement.

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                // TODO: dispose managed state (managed objects)
            }

            // TODO: free unmanaged resources (unmanaged objects) and override finalizer
            // TODO: set large fields to null
            disposedValue = true;
        }
    }

    // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
    // ~Alien()
    // {
    //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}

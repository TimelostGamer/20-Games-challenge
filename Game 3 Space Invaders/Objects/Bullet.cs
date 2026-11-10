using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe.Graphics;

namespace Game_3_Space_Invaders.Objects;


internal class Bullet : IDisposable
{
    private bool disposedValue;

    public Sprite BulletSprite { get; private set; }

    public Vector2 Position { get; set; }

    public int BulletSpeed { get; set; }

    
    public void Initialize(Texture2D sprite)
    {
        BulletSprite = new(new TextureRegion(sprite, 0, 0, 3, 5));
        BulletSprite.Scale = new Vector2(10, 10);

        BulletSpeed = 7;
    }

    public void Update()
    {
        Position -= Vector2.UnitY * BulletSpeed;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        BulletSprite.Draw(spriteBatch, Position);
        //spriteBatch.Draw(BulletSprite.Region.Texture, GetBounds(), Color.Red);
    }

    public Rectangle GetBounds()
    {
        Rectangle bounds = new((int)Position.X, (int)Position.Y, 
            (int)BulletSprite.Width, (int)BulletSprite.Height);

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
    // ~Bullet()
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

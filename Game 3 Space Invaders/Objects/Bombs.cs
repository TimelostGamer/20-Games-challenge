using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe.Graphics;

namespace Game_3_Space_Invaders.Objects;


internal class Bombs : IDisposable
{

    private bool disposedValue;

    public Sprite BombSprite { get; private set; }

    public Vector2 Position { get; set; }

    public int BombSpeed { get; set; }


    public void Initialize(Texture2D sprite)
    {
        BombSprite = new(new TextureRegion(sprite, 0, 0, 8, 8));
        BombSprite.Scale = new Vector2(5, 5);

        BombSpeed = 7;
    }

    public void Update()
    {
  
        Position += Vector2.UnitY * BombSpeed;
        
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        BombSprite.Draw(spriteBatch, Position);
        //spriteBatch.Draw(BombSprite.Region.Texture, GetBounds(), Color.Red);
    }

    public Rectangle GetBounds()
    {
        Rectangle bounds = new((int)Position.X + 20, (int)Position.Y + 20,
            (int)(BombSprite.Width * 0.5f), (int)(BombSprite.Height * 0.5f)); // Slightly smaller than sprite.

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

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using UntitledEngineThingMaybe.Graphics;
using UntitledEngineThingMaybe.Objects;

namespace Game_4_Asteroids.Objects;


internal class Bullet : Entity
{
    public int BulletSpeed { get; set; }

    public int LifeTime;

    public Vector2 Direction;


    public Bullet(Texture2D sprite, Vector2 direction)
    {
        Sprite = new(new TextureRegion(sprite, 0, 0, 9, 9));

        Direction = direction;
    }

    public override void Initialize()
    {
        base.Initialize();

        Sprite.Scale = new Vector2(4, 4);

        LifeTime = 80;

        BulletSpeed = 6;

    }

    public override void Update(GameTime gameTime)
    {
        Position += Direction * BulletSpeed;

        LifeTime--;
        if (LifeTime <= 0)
        {
            Dispose();
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        Sprite.Draw(spriteBatch, Position);
        //spriteBatch.Draw(Sprite.Region.Texture, GetBounds(), Color.Red);

    }


    public Rectangle GetBounds()
    {
        Rectangle bounds = new((int)Position.X, (int)Position.Y,
            (int)Sprite.Width, (int)Sprite.Height);

        return bounds;
    }
}

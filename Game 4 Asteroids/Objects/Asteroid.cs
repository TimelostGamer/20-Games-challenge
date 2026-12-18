using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using UntitledEngineThingMaybe.Graphics;
using UntitledEngineThingMaybe.Objects;

namespace Game_4_Asteroids.Objects;


internal class Asteroid : Entity
{

    private static Random Random = Random.Shared;

    private int _rotationSpeed;

    public int SplitCount;

    public int Size;

    public int Speed;

    public Vector2 Direction;


    public Asteroid(Texture2D sprite)
    {
        Sprite = new(new TextureRegion(sprite, 0, 0, 10, 10));
    }

    public void Initialize(int size)
    {
        base.Initialize();

        Direction = new Vector2(Random.Next(-30, 30), Random.Next(-30, 30));

        Size = size;

        Speed = Random.Next(5, 15);

        SplitCount = 2;

        Sprite.CenterOrigin();

        _rotationSpeed = Random.Next(1, 7);

        Sprite.Scale = new Vector2(4 * size, 4 * size);

    }

    public override void Update(GameTime gameTime)
    {
        Sprite.Rotation += (float)(_rotationSpeed * gameTime.ElapsedGameTime.TotalSeconds);

        Position += Direction * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        Sprite.Draw(spriteBatch, Position);
        //spriteBatch.Draw(Sprite.Region.Texture, GetBounds(), Color.Red);
    }

    public Rectangle GetBounds()
    {
        Rectangle bounds = new((int)Position.X - 60, (int)Position.Y - 60,
            (int)Sprite.Width, (int)Sprite.Height);

        return bounds;
    }

    public void SplitAsteroid(List<Asteroid> asteroidList)
    {
        // Create the two new asteroids and set their sizes

        if (Size > 1)
        {
            for (int i = 0; i < SplitCount; i++)
            {
                Asteroid asteroid = new(Sprite.Region.Texture);
                asteroid.Initialize(Size - 1);

                asteroid.Position = Position + new Vector2(Random.Next(-130, 130), Random.Next(-130, 130));

                asteroidList.Add(asteroid);
            }

            Position = new Vector2(2000, 2000);
        }
        else
        {
            Position = new Vector2(2000, 2000);
            //Dispose();
        }
    }
}

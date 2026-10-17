using Game_1_Pong.Objects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;
using UntitledEngineThingMaybe.Scenes;

namespace Game_1_Pong.Scenes;


public class GameScene : Scene
{
    // Screen bounds.
    private Rectangle _gameBounds;

    // Paddles and ball.
    private Paddle _p1Paddle;
    private Paddle _p2Paddle;
    private Ball _ball;

    // Sprites.
    private Sprite _p1PaddleSprite;
    private Sprite _p2PaddleSprite;
    private Sprite _ballSprite;
    private TextureRegion _collisionTexture;

    // Collision cooldown.
    private TimeSpan _collisionTimer;

    // Points.
    private int pointsToWin = 5;
    private int p1Points;
    private int p2Points;


    public override void Initialize()
    {
        base.Initialize();

        Console.WriteLine($"GameScene is the active scene!\n");
        _gameBounds = Core.GraphicsDevice.PresentationParameters.Bounds;

        // Set ball position.
        _ball.position = new Vector2(_gameBounds.X + _gameBounds.Width * 0.5f, _gameBounds.Y + _gameBounds.Height * 0.5f);
        _ball.Initialize(Content);
        _ball.RandomizeVelocity();

        // Set paddle positions
        // P2 is set to -81 pixels so it aligns with the wall.
        _p1Paddle.position = new Vector2(_gameBounds.X, _gameBounds.Y + _gameBounds.Height * 0.3f);
        _p2Paddle.position = new Vector2(_gameBounds.X + _gameBounds.Width - 81f, 
            _gameBounds.Y + _gameBounds.Height * 0.3f);

        // Collision timer.
        _collisionTimer = TimeSpan.Zero;

        // Points and player numbers.
        p1Points = 0;
        p2Points = 0;

        _p1Paddle.playerNumber = 1;
        _p2Paddle.playerNumber = 2;

        Console.WriteLine($"The amount of points needed to win is {pointsToWin}\n");
    }

    public override void LoadContent()
    {
        // Load ball sprite.
        _ballSprite = new(new TextureRegion(Content.Load<Texture2D>("Images/Ball"), 0, 0, 9, 9));
        _ballSprite.Scale = new Vector2(7f, 7f);
        _ball = new(_ballSprite);

        // Load paddle sprites
        _p1PaddleSprite = new(new TextureRegion(Content.Load<Texture2D>("Images/Paddle"), 3, 0, 13, 33));
        _p1PaddleSprite.Scale = new Vector2(9f, 9f);
        _p1Paddle = new(_p1PaddleSprite);

        _p2PaddleSprite = new(new TextureRegion(Content.Load<Texture2D>("Images/Paddle"), 3, 0, 13, 33));
        _p2PaddleSprite.Scale = new Vector2(9f, 9f);
        _p2Paddle = new(_p2PaddleSprite);

        // Debug color thing. dk when Ill be able to use it.
        _collisionTexture = new TextureRegion(Content.Load<Texture2D>("Images/FlatColor"), 0, 0, 1, 1);
    }

    public override void Update(GameTime gameTime)
    {

       // Win condition
        if (p1Points >= pointsToWin)
        {
            Console.WriteLine("Player 1 wins!");
            return;
        } 
        if (p2Points >= pointsToWin)
        {
            Console.WriteLine("Player 2 wins!");
            return;
        }

        // Update objects
        _p1Paddle.Update();
        _p2Paddle.Update();
        _ball.Update();

        // Increase timer.
        _collisionTimer += gameTime.ElapsedGameTime;

        CheckCollision();
    }

    public void CheckCollision()
    {
        // Get object bounds.
        Rectangle ballBounds = _ball.GetBounds();
        Rectangle p1PaddleBounds = _p1Paddle.GetBounds();
        Rectangle p2PaddleBounds = _p2Paddle.GetBounds();

        // Check if ball is colliding with top/bottom walls.
        if (ballBounds.Top < _gameBounds.Top)
        {
            _ball.Bounce(Vector2.UnitY);
        }
        else if (ballBounds.Bottom > _gameBounds.Bottom)
        {
            _ball.Bounce(-Vector2.UnitY);
        }

        // Check left and right walls
        if (ballBounds.Left < _gameBounds.Left)
        {
            _ball.Bounce(Vector2.UnitX);
            p2Points++;
            Reset();
        }
        else if (ballBounds.Right > _gameBounds.Right)
        {
            _ball.Bounce(-Vector2.UnitX);
            p1Points++;
            Reset();
        }

        // Check if its colliding with paddles
        if (_collisionTimer >= TimeSpan.FromSeconds(1))
        {
            // Bounce and reset timer.
            if (ballBounds.Intersects(p1PaddleBounds))
            {
                _collisionTimer = TimeSpan.Zero;
                _ball.Bounce(Vector2.UnitX);
            }
            else if (ballBounds.Intersects(p1PaddleBounds))
            {
                _collisionTimer = TimeSpan.Zero;
                _ball.Bounce(-Vector2.UnitX);
            }

        }


        // Paddle collision.
        if (p1PaddleBounds.Top < _gameBounds.Top)
        {
            _p1Paddle.position.Y = _gameBounds.Top;
        }
        if (p1PaddleBounds.Bottom > _gameBounds.Bottom)
        {
            _p1Paddle.position.Y = _gameBounds.Bottom - _p2PaddleSprite.Height;
        }

        if (p2PaddleBounds.Top < _gameBounds.Top)
        {
            _p2Paddle.position.Y = _gameBounds.Top;
        }
        if (p2PaddleBounds.Bottom > _gameBounds.Bottom)
        {
            _p2Paddle.position.Y = _gameBounds.Bottom - _p2PaddleSprite.Height;
        }
    }


    public override void Draw(GameTime gameTime)
    {
        // Start batch.
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointWrap);

        // Draw objects.
        _ball.Draw(Core.SpriteBatch, _ball.position);
        _p1Paddle.Draw(_collisionTexture);
        _p2Paddle.Draw(_collisionTexture);


        Core.SpriteBatch.End();
    }

    public void Reset()
    {
        // Reset ball position
        _ball.position = new Vector2(_gameBounds.X + _gameBounds.Width * 0.5f, _gameBounds.Y + _gameBounds.Height * 0.5f);

        // Reset paddle positions
        _p1Paddle.position = new Vector2(_gameBounds.X, _gameBounds.Y + _gameBounds.Height * 0.3f);
        _p2Paddle.position = new Vector2(_gameBounds.X + _gameBounds.Width - 81f,
            _gameBounds.Y + _gameBounds.Height * 0.3f);

        _ball.RandomizeVelocity();

        PrintScore();
    }

    public void PrintScore()
    {
        Console.WriteLine($"Player 1 has {p1Points} points.\n");
        Console.WriteLine($"Player 2 has {p2Points} points.\n");
    }
}

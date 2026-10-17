using Game_2_Breakout.Objects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;
using UntitledEngineThingMaybe.Scenes;

namespace Game_2_Breakout.Scenes;


public class GameScene : Scene
{
    private TextureRegion _collisionTexture;

    // Screen bounds.
    private Rectangle _gameBounds;

    // Objects
    private Paddle _playerPaddle;
    private Ball _ball;
    private List<Blocks> _blocks;
    private readonly int _blockCount = 49;

    private int _lives = 3;


    public override void Initialize()
    {
        base.Initialize();

        Console.WriteLine($"GameScene is the active scene!\n");
        _gameBounds = Core.GraphicsDevice.PresentationParameters.Bounds;

        // Initialize and position the paddle.
        _playerPaddle.Initialize();
        _playerPaddle.position = new Vector2(_gameBounds.X + _gameBounds.Width * 0.5f, _gameBounds.Y + _gameBounds.Height - 35);

        // Initialize and position the ball.
        _ball.Initialize(Content);
        _ball.position = new Vector2(_gameBounds.X + _gameBounds.Width * 0.5f, _gameBounds.Y + _gameBounds.Height * 0.5f);

        // Create the blocks
        int xOffset = 0;
        int yOffset = 0;
        foreach (var block in _blocks )
        {
            // Set size and positions.
            block.Initialize();
            block.Position = new Vector2(_gameBounds.X + xOffset, _gameBounds.Y + yOffset);

            xOffset += 190;
            if (xOffset > _gameBounds.Width )
            {
                yOffset += 40;
                xOffset = 0;
            }
        }
    }

    public override void LoadContent()
    {
        // Paddle and ball.
        _playerPaddle = new(new Sprite(new TextureRegion(Content.Load<Texture2D>("Images/Paddle"), 3, 0, 13, 33)));
        _ball = new(new Sprite(new TextureRegion(Content.Load<Texture2D>("Images/Ball"), 0, 0, 9, 9)));
        
        // Create blocks
        _blocks = new();
        for (int i = 0; i < _blockCount; i++)
        {
            _blocks.Add(new(new Sprite(new TextureRegion(Content.Load<Texture2D>("Images/Block"), 0, 0, 19, 4))));
        }
        _collisionTexture = new TextureRegion(Content.Load<Texture2D>("Images/FlatColor"), 0, 0, 1, 1);
    }

    public override void Update(GameTime gameTime)
    {
        _playerPaddle.Update();
        _ball.Update();

        CheckCollision();
        CheckGameOver();
    }

    public override void Draw(GameTime gameTime)
    {
        // Start spritebatch.
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointWrap);

        // Draw objects
        _playerPaddle.Draw(_collisionTexture);
        _ball.Draw();
        foreach (var block in _blocks)
        {
            block.Draw();
        }
        
        // End spritebatch.
        Core.SpriteBatch.End();
    }


    public void CheckCollision()
    {
        // Im unsure how to prevent the ball from going between the blocks and stage, making it bounce rapidly.

        // Get object bounds.
        Rectangle ballBounds = _ball.GetBounds();
        Rectangle paddleBounds = _playerPaddle.GetBounds();

        // Check if ball is colliding with top/bottom walls.
        if (ballBounds.Top < _gameBounds.Top)
        {
            _ball.Bounce(Vector2.UnitY);
            Console.WriteLine("You win!");
        }
        else if (ballBounds.Bottom > _gameBounds.Bottom)
        {
            _ball.Bounce(-Vector2.UnitY);
            --_lives;
            Console.WriteLine($"You have {_lives} lives left\n");
        }

        // Check left and right walls.
        if (ballBounds.Left < _gameBounds.Left)
        {
            _ball.Bounce(Vector2.UnitX);
        }
        else if (ballBounds.Right > _gameBounds.Right)
        {
            _ball.Bounce(-Vector2.UnitX);
        }


        // Paddle collision.
        if (paddleBounds.Left < _gameBounds.Left)
        {
            _playerPaddle.position.X = _gameBounds.Left;
        }
        else if (paddleBounds.Right > _gameBounds.Right)
        {
            _playerPaddle.position.X = _gameBounds.Right - 50f;
        }


        // Ball - Paddle collision.
        if (ballBounds.Intersects(paddleBounds))
        {
            _ball.Bounce(-Vector2.UnitY);
        }

        // Block - Ball collision.
        foreach (var block in _blocks)
        {
            if (ballBounds.Intersects(block.GetBounds()))
            {
                _ball.Bounce(Vector2.UnitY);
                block.RemoveBlock();
            }
        }
    }

    public void CheckGameOver()
    {
        if (_lives <= 0)
        {
            Console.WriteLine("Game Over!\n");
            _ball.position = new Vector2(_gameBounds.X + _gameBounds.Width * 0.5f, _gameBounds.Y + _gameBounds.Height * 0.5f);
        }
        else
        {
            return;
        }
    }
}

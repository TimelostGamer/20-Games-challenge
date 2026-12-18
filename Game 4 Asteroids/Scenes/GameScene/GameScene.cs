using Game_4_Asteroids.Objects;
using Game_4_Asteroids.Scenes.GameScene.UI;
using Gum;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Graphics;
using UntitledEngineThingMaybe.Scenes;

namespace Game_4_Asteroids.Scenes.GameScene;


internal class GameScene : Scene
{

    // Screen
    private Rectangle _screenBounds = Core.GraphicsDevice.PresentationParameters.Bounds;

    // UI
    private GumService GumUI => Game4.GumUI;
    private GameSceneUI _gameSceneUI;

    // Player
    private Ship _playerShip;
    private Texture2D _shipSprite;
    private Texture2D _bulletSprite;
    private int _shipLives;
    private List<Bullet> _activeBullets;
    private bool _gameOver;
    
    // Invincibility
    bool _isInvincible;
    int _invincibilityTime;
    

    // Asteroids
    private List<Asteroid> _activeAsteroids;
    private int _asteroidStartCount;
    private Texture2D _asteroidSprite;


    public override void LoadContent()
    {
        _shipSprite = Content.Load<Texture2D>("Images/Ship");
        _bulletSprite = Content.Load<Texture2D>("Images/Ball");

        _asteroidSprite = Content.Load<Texture2D>("Images/Asteroid");   
    }

    public override void Initialize()
    {
        base.Initialize();

        InitializeShip();

        InitializeAsteroids();

        InitializeUI();
    }

    public override void Update(GameTime gameTime)
    {
        if (!_gameOver)
        {
            UpdateShip(gameTime);
            UpdateAsteroids(gameTime);
            UpdateBullets(gameTime);
        }

        GumUI.Update(gameTime);
        _gameSceneUI.UpdateShipLives(_shipLives);

        CollisionChecks();
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(Color.Gray);

        Core.SpriteBatch.Begin(samplerState: SamplerState.PointWrap);
        
        if (_isInvincible)
        {
            _playerShip.Sprite.Draw(Core.SpriteBatch, _playerShip.Position, Color.Blue);
        }
        else
        {
            _playerShip.Draw(Core.SpriteBatch);
        }

        foreach (Asteroid asteroid in _activeAsteroids)
        {
            asteroid.Draw(Core.SpriteBatch);
        }

        foreach (Bullet bullet in _activeBullets)
        {
            bullet.Draw(Core.SpriteBatch);
        }

        GumUI.Draw();

        Core.SpriteBatch.End();
    }


    private void CollisionChecks()
    {
        // Loop the Ship.
        ScreenLoopShip();


        // Asteroid, Ship, bullet collisions.
        for (int i = 0; i < _activeAsteroids.Count; i++)
        {
            Rectangle shipBounds = _playerShip.GetBounds();
            Rectangle asteroidsBounds = _activeAsteroids[i].GetBounds();

            // Loop the asteroids.
            ScreenLoopAsteroid(i);

            // Ship - Asteroid collision.
            if (shipBounds.Intersects(asteroidsBounds))
            {
                if (!_isInvincible)
                {
                    _shipLives--;
                    if (_shipLives <= 0)
                    {
                        _gameOver = true;
                        Console.WriteLine("Game Over!");
                    }

                    ActivateInvincibility(120);
                    Console.WriteLine($"The ship has {_shipLives} lives left!");
                }
            }


            for (int j = 0; j < _activeBullets.Count; j++)
            {
                Rectangle bullet = _activeBullets[j].GetBounds();

                ScreenLoopBullets(j);

                // Bullet - Asteroid collision.
                if (bullet.Intersects(asteroidsBounds))
                {
                    _activeAsteroids[i].SplitAsteroid(_activeAsteroids);
                    _activeBullets[j].Position = new Vector2(9000, 9000);

                    _activeAsteroids.Remove(_activeAsteroids[i]);
                    _activeBullets.Remove(_activeBullets[j]);

                    //_activeBullets[j].Dispose();
                    //_activeAsteroids[i].Dispose();
                }
            }
        }
    }

    private void ActivateInvincibility(int frames)
    {
        _isInvincible = true;
        _invincibilityTime = frames;
    }

    private void ShootPlayerBullet(object sender, EventArgs args)
    {
        Bullet bullet = new(_bulletSprite, _playerShip.ForwardVec);
        bullet.Initialize();
        bullet.Position = _playerShip.Position + new Vector2(-16, -17);

        _activeBullets.Add(bullet);
    }

    
    private void ScreenLoopShip()
    {
        // Ship moves left.
        if (_playerShip.Position.X > _screenBounds.Right)
        {
            _playerShip.Position = new Vector2(_screenBounds.Left, _playerShip.Position.Y);
        }

        // Ship moves right.
        if (_playerShip.Position.X < _screenBounds.Left)
        {
            _playerShip.Position = new Vector2(_screenBounds.Right, _playerShip.Position.Y);
        }

        // Ship moves up.
        if (_playerShip.Position.Y < _screenBounds.Top)
        {
            _playerShip.Position = new Vector2(_playerShip.Position.X, _screenBounds.Bottom);
        }

        // Ship moves down.
        if (_playerShip.Position.Y > _screenBounds.Bottom)
        {
            _playerShip.Position = new Vector2(_playerShip.Position.X, _screenBounds.Top);
        }
    }

    private void ScreenLoopAsteroid(int i)
    {
        // Asteroid screen wrapping.

        // Asteroid moves left.
        if (_activeAsteroids[i].Position.X > _screenBounds.Right)
        {
            _activeAsteroids[i].Position = new Vector2(_screenBounds.Left, _activeAsteroids[i].Position.Y);
        }

        // Asteroid moves right.
        if (_activeAsteroids[i].Position.X < _screenBounds.Left)
        {
            _activeAsteroids[i].Position = new Vector2(_screenBounds.Right, _activeAsteroids[i].Position.Y);
        }

        // Asteroid moves up.
        if (_activeAsteroids[i].Position.Y < _screenBounds.Top)
        {
            _activeAsteroids[i].Position = new Vector2(_activeAsteroids[i].Position.X, _screenBounds.Bottom);
        }

        // Asteroid moves down.
        if (_activeAsteroids[i].Position.Y > _screenBounds.Bottom)
        {
            _activeAsteroids[i].Position = new Vector2(_activeAsteroids[i].Position.X, _screenBounds.Top);
        }
    }

    private void ScreenLoopBullets(int j)
    {
        // Bullet screen wrapping.

        // Bullet moves left.
        if (_activeBullets[j].Position.X > _screenBounds.Right)
        {
            _activeBullets[j].Position = new Vector2(_screenBounds.Left, _activeBullets[j].Position.Y);
        }

        // Bullet moves right.
        if (_activeBullets[j].Position.X < _screenBounds.Left)
        {
            _activeBullets[j].Position = new Vector2(_screenBounds.Right, _activeBullets[j].Position.Y);
        }

        // Bullet moves up.
        if (_activeBullets[j].Position.Y < _screenBounds.Top)
        {
            _activeBullets[j].Position = new Vector2(_activeBullets[j].Position.X, _screenBounds.Bottom);
        }

        // Bullet moves down.
        if (_activeBullets[j].Position.Y > _screenBounds.Bottom)
        {
            _activeBullets[j].Position = new Vector2(_activeBullets[j].Position.X, _screenBounds.Top);
        }
    }

    private void InitializeShip()
    {
        _playerShip = new();

        _playerShip.Sprite = new(new TextureRegion(_shipSprite, 0, 0, 11, 11));

        _playerShip.Initialize();

        _playerShip.Position = new Vector2(200, 200);

        _playerShip.ShootBullet += ShootPlayerBullet;

        _activeBullets = new();

        _shipLives = 3;
    }

    private void InitializeAsteroids()
    {
        _asteroidStartCount = 10;
        _activeAsteroids = new();

        for (int i = 0; i < _asteroidStartCount; i++)
        {
            Asteroid asteroid = new(_asteroidSprite);

            asteroid.Initialize(3);
            asteroid.Position = new Vector2(
                Random.Shared.Next(_screenBounds.Size.X), Random.Shared.Next(_screenBounds.Size.Y));

            _activeAsteroids.Add(asteroid);
        }
    }

    private void InitializeUI()
    {
        GumUI.Root.Children.Clear();

        _gameSceneUI = new();

    }


    private void UpdateShip(GameTime gameTime)
    {
        _playerShip.Update(gameTime);
        if (_invincibilityTime != 0)
        {
            _invincibilityTime--;
        }
        else
        {
            _isInvincible = false;
        }
    }

    private void UpdateAsteroids(GameTime gameTime)
    {
        foreach (Asteroid asteroid in _activeAsteroids)
        {
            asteroid.Update(gameTime);
        }
    }

    private void UpdateBullets(GameTime gameTime)
    {
        for (int i = 0; i < _activeBullets.Count; i++)
        {
            Bullet bullet = _activeBullets[i];
            bullet.Update(gameTime);
            if (bullet.LifeTime <= 0)
            {
                _activeBullets.Remove(bullet);
            }
        }
    }
}

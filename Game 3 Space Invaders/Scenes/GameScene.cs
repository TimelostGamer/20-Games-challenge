using Game_3_Space_Invaders.Objects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Scenes;

namespace Game_3_Space_Invaders.Scenes;


internal class GameScene : Scene
{
    // Screen
    private Rectangle _screenBounds = Core.GraphicsDevice.PresentationParameters.Bounds;
    
    // Player
    private PlayerShip _playerShip;
    private Texture2D _shipSprite;
    private Texture2D _bulletSprite;


    // Alien
    private Texture2D _alienSprite;
    private Texture2D _bombSprite;
    

    // Alien and Projectile lists
    private List<Alien> _aliensOnScreen;
    private List<Bombs> _alienBombs;    
    private List<Bullet> _playerBullets;

    // Amount of aliens
    private int alienCount;

    // Game Over
    private bool GameOver;

    // Shooting timer
    private int shootTimer;


    public override void Initialize()
    {
        base.Initialize();

        // Create player
        _playerShip = new();
        _playerShip.Initialize(_shipSprite);
        _playerShip.Position = new Vector2(_screenBounds.Width * 0.5f, _screenBounds.Height - 90);
        _playerShip.OnShootBullet += OnShootBulletPressed;
        shootTimer = 0;

        // Create projectile arrays.
        _playerBullets = new();
        _alienBombs = new();


        // Alien Creation
        alienCount = 30;
        _aliensOnScreen = new();
        for (int i = 0;  i < alienCount; i++)
        {
            _aliensOnScreen.Add(new Alien());
        }

        int xOffset = 0;
        int yOffset = 0;
        foreach (var alien in _aliensOnScreen)
        {   
            // Set size and positions.
            alien.Initialize(_alienSprite);
            alien.Position = new Vector2(_screenBounds.X + xOffset, _screenBounds.Y + yOffset);

            xOffset += 190;
            if (xOffset > _screenBounds.Width)
            {
                yOffset += 70;
                xOffset = 0;
            }
        }
    }
    
    public override void LoadContent()
    {
        // Set textures.
        _shipSprite = Content.Load<Texture2D>("Images/Ship");
        _bulletSprite = Content.Load<Texture2D>("Images/Bullet");

        _alienSprite = Content.Load<Texture2D>("Images/Alien");
        _bombSprite = Content.Load<Texture2D>("Images/Bomb");
    }

    public override void Update(GameTime gameTime)
    {
        if (!GameOver)
        {
            // Update player and objects.
            _playerShip.Update();
            UpdatePlayerBullets();
            shootTimer++;

            UpdateAliens(_screenBounds);
            UpdateEnemyBombs();

            CollisionTests();

            foreach (Alien alien in _aliensOnScreen)
            {
                if (alien.Position.Y > _screenBounds.Bottom)
                {
                    GameOver = true;
                }
            }
        }
        else
        {
            Console.WriteLine("Game Over");
        }
        
    }

    public override void Draw(GameTime gameTime)
    {
        // Start batch.
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointWrap);

        // Draw ship and objects.
        _playerShip.Draw(Core.SpriteBatch);

        foreach (Bullet bullet in _playerBullets)
        {
            bullet.Draw(Core.SpriteBatch);
        }

        foreach (Alien alien in _aliensOnScreen)
        {
            alien.Draw(Core.SpriteBatch);
        }

        foreach (Bombs bomb in _alienBombs)
        {
            bomb.Draw(Core.SpriteBatch);
        }

        // End batch.
        Core.SpriteBatch.End();
    }

    private void OnShootBulletPressed(object sender, EventArgs args)
    {
        if (shootTimer >= 13)
        {
            Bullet bullet = new(); // create

            bullet.Initialize(_bulletSprite);
            bullet.Position = _playerShip.Position; // set it to the ships current pos
            bullet.Position += new Vector2(28, 0); // slight offset so its centered

            _playerBullets.Add(bullet);
            shootTimer = 0;
        }
    }

    public void UpdatePlayerBullets()
    {
        // Update any active bullets.
        for (int i = 0; i < _playerBullets.Count; i++)
        {
            Bullet bullet = _playerBullets[i];

            bullet.Update();

            if (bullet.Position.Y <= _screenBounds.Top)
            {
                bullet.Dispose();
                _playerBullets.Remove(bullet);
            }
        }
    }

    public void UpdateEnemyBombs()
    {
        // Update any active bullets.
        for (int i = 0; i < _alienBombs.Count; i++)
        {
            Bombs bomb = _alienBombs[i];

            bomb.Update();

            if (bomb.Position.Y >= _screenBounds.Bottom)
            {
                bomb.Dispose();
                _alienBombs.Remove(bomb);
            }
        }
    }

    public void UpdateAliens(Rectangle screenBounds)
    {
        for (int i = 0; i < _aliensOnScreen.Count; i++)
        {
            // Update aliens and drop bombs
            Alien alien = _aliensOnScreen[i];
            alien.Update(screenBounds);

            // Drop bomb.
            int chance = 1;
            int num = Random.Shared.Next(0, 180);
            if (num == chance)
            {
                Bombs bomb = new();

                bomb.Initialize(_bombSprite);
                bomb.Position = alien.Position;
                
                _alienBombs.Add(bomb);
            }
        }
    }
    
    public void CollisionTests()
    {
        for (int i = 0; i < _aliensOnScreen.Count; i++)
        {
            Alien alien = _aliensOnScreen[i];
            Rectangle bounds = alien.GetBounds();

            // Alien - Bullet collision.
            for (int j = 0; j < _playerBullets.Count; j++)
            {
                Bullet bullet = _playerBullets[j];
                if (bounds.Intersects(bullet.GetBounds()))
                {
                    _aliensOnScreen.Remove(alien);
                    alien.Dispose();
                    bullet.Position -= new Vector2(0, 900);
                    bullet.Dispose();
                }
            }

            // Alien - ship collision.
            if (bounds.Intersects(_playerShip.GetBounds()))
            {
                GameOver = true;
            }
        }

        for (int i = 0; i < _alienBombs.Count; i++)
        {
            Bombs bomb = _alienBombs[i];
            Rectangle bombBounds = _alienBombs[i].GetBounds();

            // Bomb - ship collision
            if (bombBounds.Intersects(_playerShip.GetBounds()))
            {
                GameOver = true;
            }

            // Bullet - bomb collision
            for (int j = 0; j < _playerBullets.Count; j++)
            {
                Bullet bullet = _playerBullets[j];

                if (bombBounds.Intersects(bullet.GetBounds()))
                {
                    _alienBombs.Remove(bomb);
                    bomb.Dispose();
                    bullet.Position -= new Vector2(0, 900);
                    bullet.Dispose();
                }
            }
        }

        if (_playerShip.Position.X >= _screenBounds.Right)
        {
            _playerShip.Position = new Vector2(_screenBounds.Right, _playerShip.Position.Y);
        }
        else if (_playerShip.Position.X <= _screenBounds.Left)
        {
            _playerShip.Position = new Vector2(_screenBounds.Left, _playerShip.Position.Y);
        }
    }
}

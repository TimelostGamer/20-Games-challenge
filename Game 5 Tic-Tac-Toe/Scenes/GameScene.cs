using Game_5_Tic_Tac_Toe.UI;
using Gum;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Scenes;

namespace Game_5_Tic_Tac_Toe.Scenes.GameScene;


internal class GameScene : Scene
{

    private GumService GumUI => Game5.GumUI;

    private float DeltaTime;

    private Pieces[,] GameGrid;

    private int GridSizeX;
    private int GridSizeY;

    private Texture2D GameBoard;
    private Texture2D CircleTexture;
    private Texture2D CrossTexture;

    private enum Pieces
    {
        Empty,
        Circle,
        Cross
    }

    private enum GameState
    {
        GameOver,
        PlayerTurn,
        ComputerTurn
    }

    public override void LoadContent()
    {
        GameBoard = Content.Load<Texture2D>("Images/Tic-Tac-Toe Board");
        CircleTexture = Content.Load<Texture2D>("Images/button_round_flat");
        CrossTexture = Content.Load<Texture2D>("Images/icon_cross");
    }

    public override void Initialize()
    {
        base.Initialize();

        InitializeUI();
        
        GridSizeX = 3;
        GridSizeY = 3;

        GameGrid = new Pieces[GridSizeX, GridSizeY];
        for (int i = 0; i < GridSizeX; i++)
        {
            for (int j = 0; j < GridSizeY; j++)
            {
                GameGrid[i, j] = Pieces.Empty;
                Console.WriteLine(GameGrid[i, j]);
            }
        }

    }

    public override void Update(GameTime gameTime)
    {
        DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        GumUI.Update(gameTime);

    }

    public override void Draw(GameTime gameTime)
    {
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointWrap);

        GumUI.Draw();

        Core.SpriteBatch.End();
    }

    private void InitializeUI()
    {
        GumUI.Root.Children.Clear();

        Panel panel = new();
        panel.Anchor(Gum.Wireframe.Anchor.Center);
        panel.AddToRoot();

        BoardButton button = new();
        panel.AddChild(button);

    }
}
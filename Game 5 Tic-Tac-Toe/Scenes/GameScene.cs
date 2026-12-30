using Game_5_Tic_Tac_Toe.UI;
using Gum;
using Gum.Forms.Controls;
using Gum.GueDeriving;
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
        
        GridSizeX = 3;
        GridSizeY = 3;

        GameGrid = new Pieces[GridSizeX, GridSizeY];
        for (int i = 0; i < GridSizeX; i++)
        {
            for (int j = 0; j < GridSizeY; j++)
            {
                GameGrid[i, j] = Pieces.Empty;
            }
        }
        
        InitializeUI();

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


        
        Panel backgroundPanel = new();
        backgroundPanel.Anchor(Gum.Wireframe.Anchor.Center);
        backgroundPanel.Width = 700;
        backgroundPanel.Height = 700;
        backgroundPanel.AddToRoot();
        
        
        RectangleRuntime colorRectangle = new();
        colorRectangle.Dock(Gum.Wireframe.Dock.Fill);
        colorRectangle.IsFilled = true;
        colorRectangle.FillColor = Color.Blue;
        backgroundPanel.AddChild(colorRectangle);

        
        Label outputLabel = new();
        outputLabel.Anchor(Gum.Wireframe.Anchor.Bottom);
        outputLabel.Y = -120;
        outputLabel.Width = 50;
        outputLabel.Height = 50;

        string output = "";
        for (int i = 0; i < GridSizeX; i++)
        {
            for (int j = 0; j < GridSizeY; j++)
            {
                output += GameGrid[i, j].ToString();
            }
            output += "\n";
        }

        outputLabel.Text = output;
        backgroundPanel.AddChild(outputLabel);
        



        /*
        SpriteRuntime sprite = new();
        sprite.Dock(Gum.Wireframe.Dock.Fill);
        sprite.SourceFileName = "Images/Tic-Tac-Toe Board";
        backgroundPanel.AddChild(sprite);

        
        StackPanel buttonPanel = new();
        buttonPanel.Anchor(Gum.Wireframe.Anchor.Center);
        buttonPanel.Dock(Gum.Wireframe.Dock.Fill);
        backgroundPanel.AddChild(buttonPanel);
        

        Grid buttonGrid = new();
        buttonPanel.AddChild(buttonGrid);
        buttonGrid.Anchor(Gum.Wireframe.Anchor.Center);
        
        buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        
        buttonGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        buttonGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        buttonGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        

        // Todo: add buttons. Probably some alignment thing I can do.
        for (int i = 0; i < GridSizeX; i++)
        {
            for (int j = 0; j < GridSizeY; j++)
            {
                
                RectangleRuntime color2Rectangle = new();
                color2Rectangle.Dock(Gum.Wireframe.Dock.Fill);
                color2Rectangle.IsFilled = true;
                color2Rectangle.FillColor = Color.Red;
                buttonGrid.AddChild(color2Rectangle, i, j);
                

                BoardButton button = new();
                buttonGrid.AddChild(button, i, j);
                

            }
        }
        */

        /*
        int xOffset = 0;
        int yOffset = 0;
        for (int i = 0; i < 9; i++)
        {

            BoardButton button = new();
            button.Width = 70;
            button.Height = 70;
            button.X += xOffset;
            button.Y += yOffset;
            backgroundPanel.AddChild(button);

            xOffset += 160;
            if (xOffset > backgroundPanel.Width)
            {
                xOffset = 0;
                yOffset += 70;
            }
        }
        */
        

    }

    private void OutputGrid()
    {
        for (int i = 0; i < GridSizeX; i++)
        {
            for (int j = 0; j < GridSizeY; j++)
            { 
                Console.Write(GameGrid[i, j]);
            }

            Console.Write("\n");
        }
    }

}
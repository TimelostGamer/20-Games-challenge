using Gum;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using UntitledEngineThingMaybe;
using UntitledEngineThingMaybe.Scenes;

namespace Game_4_Asteroids.Scenes;


internal class MenuScene : Scene
{

    private GumService GumUI => Game4.GumUI;

    public override void LoadContent()
    {

    }

    public override void Initialize()
    {
        base.Initialize();

        InitializeUI();
    }

    public override void Update(GameTime gameTime)
    {
        
        GumUI.Update(gameTime);

    }

    public override void Draw(GameTime gameTime)
    {
        Core.SpriteBatch.Begin();

        GumUI.Draw();

        Core.SpriteBatch.End();
    }


    public void InitializeUI()
    {
        GumUI.Root.Children.Clear();

        Panel panel = new();
        panel.Dock(Dock.Fill);
        panel.AddToRoot();

        StackPanel buttonPanel = new();
        buttonPanel.Anchor(Anchor.Center);
        buttonPanel.Spacing = 5;
        panel.AddChild(buttonPanel);

        Button playButton = new();
        buttonPanel.AddChild(playButton);
        playButton.Width = 200;
        playButton.Height = 50;
        playButton.Text = "Play";
        playButton.Click += (obj, e) =>
        {
            Core.ChangeScene(new GameScene.GameScene());
        };

        Button exitButton = new();
        buttonPanel.AddChild(exitButton);
        exitButton.Width = 200;
        exitButton.Height = 50;
        exitButton.Text = "Exit";
        exitButton.Click += (obj, e) =>
        {
            Core.Instance.Exit();
        };
    }
}

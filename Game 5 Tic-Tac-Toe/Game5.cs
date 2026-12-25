using Gum;
using Game_5_Tic_Tac_Toe.Scenes.GameScene;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using UntitledEngineThingMaybe;

namespace Game_5_Tic_Tac_Toe;


public class Game5 : Core
{

    public static GumService GumUI => GumService.Default;

    public Game5() : base("Tic-Tac-Toe", 1280, 720, false)
    {

    }

    protected override void Initialize()
    {
        base.Initialize();

        InitializeUI();

        ChangeScene(new GameScene());
    }

    protected override void LoadContent()
    {

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here


        base.Draw(gameTime);
    }


    private void InitializeUI()
    {
        GumUI.Initialize(this, Gum.Forms.DefaultVisualsVersion.V3);

        GumUI.ContentLoader.XnaContentManager = Core.Content;

        /*
        var button = new Button();
        button.AddToRoot();
        button.Width = 200;
        button.Anchor(Anchor.Center);
        button.Click += (_, _) => button.Text = $"Clicked\n{System.DateTime.Now}";
        */

        //FrameworkElement.KeyboardsForUiControl.Add(GumUI.Keyboard);
        //FrameworkElement.TabReverseKeyCombos.Add(new KeyCombo());

        // Tba: keyboard/controller controls
    }
}
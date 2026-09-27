using Game_1_Pong.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using UntitledEngineThingMaybe;

namespace Game_1_Pong;


public class Game1 : Core
{
    public Game1() : base("Pong", 1280, 720, false)
    {

    }
    
    protected override void Initialize()
    {
        base.Initialize();

        

        ChangeScene(new GameScene());
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        

        base.Draw(gameTime);
    }
}

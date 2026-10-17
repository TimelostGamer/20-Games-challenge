using Microsoft.Xna.Framework.Input;
using UntitledEngineThingMaybe.Input;

namespace Game_2_Breakout;


/// <summary>
/// The controller for the Breakout game.
/// </summary>
internal class GameController : BaseGameController
{
    public override bool MovementLeft()
    {
        return SKeyboardInfo.IsKeyDown(Keys.A) ||
            SKeyboardInfo.IsKeyDown(Keys.Left);
    }

    public override bool MovementRight()
    {
        return SKeyboardInfo.IsKeyDown(Keys.D) || 
            SKeyboardInfo.IsKeyDown(Keys.Right);
    }
}

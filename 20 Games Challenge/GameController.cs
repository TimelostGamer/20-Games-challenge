using Microsoft.Xna.Framework.Input;
using UntitledEngineThingMaybe.Input;

namespace Game_1_Pong;


/// <summary>
/// The controller for the pong game.
/// </summary>
internal class GameController : BaseGameController
{
    // P1 Movement.
    public bool P1MovementUp()
    {
        return SKeyboardInfo.IsKeyDown(Keys.W);
    }

    public bool P1MovementDown()
    {
        return SKeyboardInfo.IsKeyDown(Keys.S);
    }

    // P2 movement.
    public bool P2MovementUp()
    {
        return SKeyboardInfo.IsKeyDown(Keys.Up);
    }

    public bool P2MovementDown()
    {
        return SKeyboardInfo.IsKeyDown(Keys.Down);
    }

}

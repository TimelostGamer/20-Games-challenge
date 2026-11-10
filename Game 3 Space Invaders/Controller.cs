
using Microsoft.Xna.Framework.Input;
using UntitledEngineThingMaybe.Input;

namespace Game_3_Space_Invaders;


internal class Controller : BaseGameController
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

    public override bool Action()
    {
        return SKeyboardInfo.WasKeyJustPressed(Keys.Space) ||
            SKeyboardInfo.WasKeyJustPressed(Keys.Enter);
    }
}

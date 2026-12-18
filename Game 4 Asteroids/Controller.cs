using Microsoft.Xna.Framework.Input;
using UntitledEngineThingMaybe.Input;

namespace Game_4_Asteroids;


internal class Controller : BaseGameController
{
    public override bool MovementLeft()
    {
        return SKeyboardInfo.IsKeyDown(Keys.A);
    }

    public override bool MovementRight()
    {
        return SKeyboardInfo.IsKeyDown(Keys.D);
    }

    public override bool Action()
    {
        return base.Action();
    }

    public bool Boost()
    {
        return SKeyboardInfo.IsKeyDown(Keys.Space);
    }
}

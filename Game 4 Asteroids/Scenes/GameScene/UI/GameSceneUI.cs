using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;

namespace Game_4_Asteroids.Scenes.GameScene.UI;


internal class GameSceneUI
{
    private TextRuntime _shipLives;

    public GameSceneUI()
    {
        Panel panel = new();
        panel.Dock(Dock.Fill);
        panel.Anchor(Anchor.TopLeft);
        panel.AddToRoot();



        _shipLives = new();

        _shipLives.Text = $"Ship lives: ";
        panel.AddChild(_shipLives);
    }



    public void UpdateShipLives(int lives)
    {
        _shipLives.Text = $"Ship lives: {lives}";
    }
}

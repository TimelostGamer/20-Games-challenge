using Gum.Forms.Controls;
using System;

namespace Game_5_Tic_Tac_Toe.UI;


internal class BoardButton : Button
{
    // Todo: Figure out how to display cross/circle when "pressed".

    public BoardButton()
    {
        Text = "";
        Click += OnPlayerClick;
    }



    private void OnPlayerClick(object sender, EventArgs args)
    {
        Console.WriteLine("Clicked!");
    }

}


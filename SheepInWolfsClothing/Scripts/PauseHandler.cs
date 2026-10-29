// v 0.3.0.0
// 10/29/26

using Godot;
using System;

public partial class PauseHandler : Control
{
	private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}

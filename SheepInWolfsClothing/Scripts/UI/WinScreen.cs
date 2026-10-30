// v 0.2.2.0
// 10/29/26

using Godot;
using System;

public partial class WinScreen : Control
{
    [Export]
    private GameManager _gameManager;

    private void OnMainMenuButtonPressed()
    {
        _gameManager.ExitToMainMenu();
    }

	private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}

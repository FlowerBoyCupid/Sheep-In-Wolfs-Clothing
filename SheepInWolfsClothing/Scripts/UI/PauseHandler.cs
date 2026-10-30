// v 0.3.0.0
// 10/29/26

using Godot;
using System;

public partial class PauseHandler : Control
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

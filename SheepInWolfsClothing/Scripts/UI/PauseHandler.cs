/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 29, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: PauseHandler.cs */
/* Last Modified: October 30, 2026 */
/* Version: 0.3.1.0 */
/* Previous Version: 0.3.0.0 */
/* Purpose: Handles pause menu and it's functions. */
/* Version Changes: Moved pause handling here. */
/***********************************************************/

// v 0.4.0.0
// v 0.3.0.0
// 10/29/26

using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class PauseHandler : Control
{
    [Export]
    private GameManager _gameManager;

    /*************************************************************************/
	/* */
	/* Function name: _Process */
	/* Description: Ran every frame. */
	/* Parameters: double delta - the time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public override void _Process(double delta)
    {
        // If pause is pressed and game is not already paused
        if (Input.IsActionJustPressed("Pause") && !GetTree().Paused)
        {
            Visible = true;

            ProcessMode = ProcessModeEnum.WhenPaused;

            GetTree().Paused = true;
        }
        // If pause is pressed and game is already paused
        else if (Input.IsActionJustPressed("Pause") && GetTree().Paused)
        {
            Visible = false;

            ProcessMode = ProcessModeEnum.Pausable;

            GetTree().Paused = false;
        }
    }

    /*************************************************************************/
	/* */
	/* Function name: OnMainMenuButtonPressed */
	/* Description: Ran when main menu button is pressed. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    private void OnMainMenuButtonPressed()
    {
        _gameManager.ExitToMainMenu();
    }

    /*************************************************************************/
	/* */
	/* Function name: OnExitButtonPressed */
	/* Description: Ran when exit button is pressed. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}

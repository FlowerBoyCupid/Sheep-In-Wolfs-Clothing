/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 29, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: WinScreen.cs */
/* Last Modified: October 31, 2026 */
/* Version: v 0.5.0.0 */
/* Previous Version: 0.2.2.0 */
/* Purpose: Handles the win screen and function of it's
buttons. */
/* Version Changes: Added functionality for loading in based
on game state. */
/***********************************************************/

using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

public partial class WinScreen : Control
{
    [Export]
    private GameManager _gameManager;

	private VictoryPortal _victoryPortal;

	/*************************************************************************/
	/* */
	/* Function name: _Process */
	/* Description: Ran every frame */
	/* Parameters: double delta - the time between frames */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public override void _Process(double delta)
    {
        if (GlobalVariables.GameWon)
			LoadMenu();
    }

	/*************************************************************************/
	/* */
	/* Function name: LoadMenu */
	/* Description: Loads the menu. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void LoadMenu()
	{
		Visible = true;

		GetTree().Paused = true;

		GlobalVariables.GameWon = false;

		_gameManager.HidePlayer();
	}

    /*************************************************************************/
	/* */
	/* Function name: OnMainMenuButtonPressed */
	/* Description: Ran upon the main menu button being pressed. */
	/* Parameters: None */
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
	/* Description: Ran upon the exit button being pressed. */
	/* Parameters: None */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}

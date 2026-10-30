/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 29, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: WinScreen.cs */
/* Last Modified: October 29, 2026 */
/* Version: 0.2.2.0 */
/* Purpose: Handles the win screen and function of it's
buttons. */
/***********************************************************/

using Godot;
using System;

public partial class WinScreen : Control
{
    [Export]
    private GameManager _gameManager;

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

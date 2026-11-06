/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 29, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: MainMenu.cs */
/* Last Modified: November 6, 2026 */
/* Version: 1.0.1.2 */
/* Previous Version: 1.0.1.1 */
/* Purpose: Handles the main menu and all functions tied
to its buttons. */
/* Version Changes: Rewrote how main game is loaded in order
to fix errors. */
/***********************************************************/

using Godot;
using System;

public partial class MainMenu : Control
{	
	private PackedScene _mainGame;

	[Export]
	private Control _creditsMenu;
	[Export]
	private Control _audioSettingsMenu;

	[Export]
	private MarginContainer _mainMenu;

	[Export]
	private string _mainGamePathName;

	[Signal]
	public delegate void LoadAudioSettingsMenuEventHandler();

	/*************************************************************************/
	/* */
	/* Function name: _Ready */
	/* Description: Ran upon the object's instatation */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public override void _Ready()
	{
		if (_creditsMenu == null)
			_creditsMenu = GetNode<Control>("CreditsMenu");
		
		if (_audioSettingsMenu == null)
			_audioSettingsMenu = GetNode<Control>("AudioSettingsMenu");

		if (_mainMenu == null)
			_mainMenu = GetNode<MarginContainer>("MarginContainer");

		if (_creditsMenu != null)
			_creditsMenu.Visible = false;
		else
			GD.PrintErr("Credits menu not found");
	}

	/*************************************************************************/
	/* */
	/* Function name: _Process */
	/* Description: Ran every frame. */
	/* Parameters: double delta - the frame time */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public override void _Process(double delta)
	{
		// During the credits menu, escape can be pressed in order to exit the menu
		if (Input.IsActionJustPressed("Pause") && _creditsMenu.Visible)
		{
			_creditsMenu.Visible = false;
			_mainMenu.Visible = true;
		}
	}

	/*************************************************************************/
	/* */
	/* Function name: OnPlayButtonPressed */
	/* Description: Ran whenever the play button is pressed. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnPlayButtonPressed()
	{
		//! I don't like this since an invalid path can be entered but I think this made
		// the errors stop I don't know how but it did so yay
		if (_mainGamePathName != null)
			GetTree().ChangeSceneToFile(_mainGamePathName);
		else
			GD.PrintErr("Main game not found");
	}

	/*************************************************************************/
	/* */
	/* Function name: OnCreditsButtonPressed */
	/* Description: Ran whenever the credits button is pressed. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnCreditsButtonPressed()
	{	
		if (_creditsMenu != null)
		{
			_creditsMenu.Visible = true;
			_mainMenu.Visible = false;
		}
		else
			GD.PrintErr("Credits menu not found");
	}

	/*************************************************************************/
	/* */
	/* Function name: OnAudioSettingsButtonPressed */
	/* Description: Ran whenever the audio settings button is pressed. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void OnAudioSettingsButtonPressed()
	{
		EmitSignal(SignalName.LoadAudioSettingsMenu);
	}

	/*************************************************************************/
	/* */
	/* Function name: OnExitButtonPressed */
	/* Description: Ran whenever the exit button is pressed. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}

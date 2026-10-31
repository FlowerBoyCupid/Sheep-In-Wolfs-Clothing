/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 29, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: MainMenu.cs */
/* Last Modified: October 30, 2026 */
/* Version: 0.4.0.0 */
/* Previous Version: 0.3.0.0 */
/* Purpose: Handles the main menu and all functions tied
to its buttons. */
/* Version Changes: Added signal for audio settings menu */
/***********************************************************/

using Godot;
using System;

public partial class MainMenu : Control
{	
	private PackedScene _mainGame;

	private Control _creditsMenu;
	private Control _audioSettingsMenu;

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
		_mainGame = ResourceLoader.Load<PackedScene>(_mainGamePathName);

		_creditsMenu = GetNode<Control>("CreditsMenu");
		// _audioSettingsMenu = GetNode<Control>("AudioSettingsMenu");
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
		if (_mainGame != null)
			GetTree().ChangeSceneToPacked(_mainGame);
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

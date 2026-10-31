/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 30, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: AudioSettingsMenu.cs */
/* Last Modified: October 30, 2026 */
/* Version: 0.4.0.0 */
/* Purpose: Handles the audio settings menu and its buttons. */
/***********************************************************/

using Godot;
using System;

public partial class AudioSettingsMenu : Control
{
	[Export]
	private MainMenu _mainMenu;

	[Export]
	private HSlider _sfxSlider;
	[Export]
	private HSlider _musicSlider;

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
		_sfxSlider.Value = GlobalVariables.SFXVolume;
		_musicSlider.Value = GlobalVariables.MusicVolume;

		_mainMenu.LoadAudioSettingsMenu += LoadMenu;

		Visible = false;
	}

	/*************************************************************************/
	/* */
	/* Function name: OnSFXSliderValueChanged */
	/* Description: Ran upon the SFX Slider's value changing, */
	/* Parameters: float newVolume - the update slider value */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnSFXSliderValueChanged(float newVolume)
	{
		GlobalVariables.SFXVolume = newVolume;

		AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("SFX"), GlobalVariables.SFXVolume);
	}

	/*************************************************************************/
	/* */
	/* Function name: OnMusicSliderValueChanged */
	/* Description: Ran upon the Music Slider's value changing, */
	/* Parameters: float newVolume - the update slider value */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnMusicSliderValueChanged(float newVolume)
	{
		GlobalVariables.MusicVolume = newVolume;

		AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Music"), GlobalVariables.MusicVolume);
	}

	/*************************************************************************/
	/* */
	/* Function name: LoadMenu */
	/* Description: Makes the menu visible via signal. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void LoadMenu()
	{
		this.Visible = true;
	}

	/*************************************************************************/
	/* */
	/* Function name: OnMainMenuButtonPressed */
	/* Description: Ran whenever main menu button is pressed. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void OnMainMenuButtonPressed()
	{
		this.Visible = false;
	}
}

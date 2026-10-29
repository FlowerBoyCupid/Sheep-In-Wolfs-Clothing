// v 0.3.0.0
// 10/29/26

using Godot;
using System;

public partial class MainMenu : Control
{	
	private PackedScene _mainGame;

	[Export]
	private string _mainGamePathName;

	public override void _Ready()
	{
		_mainGame = ResourceLoader.Load<PackedScene>(_mainGamePathName);
	}

	private void OnPlayButtonPressed()
	{	
		if (_mainGame != null)
			GetTree().ChangeSceneToPacked(_mainGame);
		else
			GD.Print("Main game not found");
	}

	private void OnCreditsButtonPressed()
	{	
		GD.Print("To be implemented");
	}

	private void OnAudioSettingsButtonPressed()
	{
		GD.Print("To be implemented");
	}

	private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}

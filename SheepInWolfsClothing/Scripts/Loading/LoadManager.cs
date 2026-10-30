/************************************************************/
/* Author: Prof. Jackslitch */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: LoadManager.cs */
/* Purpose: Handles loading different scenes. */
/***********************************************************/

using Godot;
using System;

public partial class LoadManager : Node
{
    [Signal]
    public delegate void LoadedLevelEventHandler(Resource loadedLevel);

    [Signal]
    public delegate void FinishedProcessEventHandler();

    [Export]
    public LoadingScreen _loadingScreen;

    private string _scenePath;

    /*************************************************************************/
	/* */
	/* Function name: _Ready */
	/* Description: Ran upon the object's instatation. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _loadingScreen.FadedIn += BeginLevelLoad;
        _loadingScreen.FadedOut += CompleteLoadProcess;

        GD.Print("1");
    }


    /*************************************************************************/
	/* */
	/* Function name: BeginLoadProcess */
	/* Description: Begins the loading processing for an inputted scene. */
	/* Parameters: string scenePath - the scene to be loaded's path */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void BeginLoadProcess(string scenePath)
    {
        GD.Print("2");

        _scenePath = scenePath;

        GetTree().Paused = true;

        _loadingScreen.FadeIn();

    }

    /*************************************************************************/
	/* */
	/* Function name: BeginLevelLoad */
	/* Description: Ran to load the level. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void BeginLevelLoad()
    {
        GD.Print("3");

        BackgroundLoader loadHandler = new BackgroundLoader();

        loadHandler.InitializeObject(_scenePath);
        loadHandler.FinishedLoading += CompletedLevelLoad;

        AddChild(loadHandler);
    }

    /*************************************************************************/
	/* */
	/* Function name: CompletedLevelLoad */
	/* Description: Ran upon completion of the level being loaded */
	/* Parameters: Resource loadedLevel - the fully loaded level */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void CompletedLevelLoad(Resource loadedLevel)
    {
        GD.Print("4");

        EmitSignal(SignalName.LoadedLevel, loadedLevel);

        _loadingScreen.FadeOut();
    }

    /*************************************************************************/
	/* */
	/* Function name: CompletedLoadProcess */
	/* Description: Ran upon completition of the loading process. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void CompleteLoadProcess()
    {
        GD.Print("5");

        GetTree().Paused = false;

        EmitSignal(SignalName.FinishedProcess);
    }
}

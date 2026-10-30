/************************************************************/
/* Author: Prof Jackslitch */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof. Jackslitch */
/* Assignment: Solo Project */
/* Filename: BackgroundLoader.cs */
/* Purpose: Loads following scenes in the background. */
/***********************************************************/

using Godot;
using System;
using System.Collections.Specialized;

public partial class BackgroundLoader : Node
{
    //! May need to change the parameter to BackgroundLoader if adding additional features (like AdoptiveParent)
    [Signal]
    public delegate void FinishedLoadingEventHandler(Resource loadedResource);

    private string _scenePath;

    //private Resource _loadedResource;
    
    
    //! Maybe need this in future? For now, loaders have no ambiguity concerns
    //public Node AdoptiveParent { get; private set; }

    /*************************************************************************/
	/* */
	/* Function name: IntializeObject */
	/* Description: Ran to intialize a scene. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void InitializeObject(string scenePath)
    {
        _scenePath = scenePath;
        //AdoptiveParent = adoptiveParent;
        ResourceLoader.LoadThreadedRequest(scenePath, useSubThreads: false);
    }

    /*************************************************************************/
	/* */
	/* Function name: _Process */
	/* Description: Ran every frame. */
	/* Parameters: double delta - time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public override void _Process(double delta)
    {
        //! _scenePath *shouldn't* be null because InitializeObject is called right after the new()
        ResourceLoader.ThreadLoadStatus loadStatus = ResourceLoader.LoadThreadedGetStatus(_scenePath);
        if (loadStatus == ResourceLoader.ThreadLoadStatus.Loaded)
        {
            EmitSignal(SignalName.FinishedLoading, ResourceLoader.LoadThreadedGet(_scenePath));
            QueueFree();
        }
    }
}

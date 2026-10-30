/************************************************************/
/* Author: Prof. Jackslitch */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: MapZone.cs */
/* Purpose: Code for the map zone to set connecting portals. */
/***********************************************************/

using Godot;
using System;

public partial class MapZone : Node2D
{
    public string SceneName { get; private set; }

    [Export]
    public Area2D CameraZone { get; private set; }

    [Export]
    public Area2D ZoneBoundary { get; private set; }

    [Export]
    public ZonePortal[] ZonePortals { get; private set; }

    [Signal]
    public delegate void EnteredPortalEventHandler(string anticipatedScene);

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
        SceneName = this.SceneFilePath;

        foreach (ZonePortal currentPortal in ZonePortals)
        {
            currentPortal.EnteredPortal += PortalTriggered;
        }
    }

    /*************************************************************************/
	/* */
	/* Function name: PortalTriggered */
	/* Description: Sends a signal whenever a portal is triggered. */
	/* Parameters: ZonePortal triggeringPortal - the portal that is triggering. */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void PortalTriggered(ZonePortal triggeringPortal)
    {
        EmitSignal(SignalName.EnteredPortal, triggeringPortal.ConnectedScene);
    }
}

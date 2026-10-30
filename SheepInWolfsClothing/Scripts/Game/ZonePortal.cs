/************************************************************/
/* Author: Prof. Jackslitch */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: ZonePortal.cs */
/* Purpose: Code for zone portal to signal scene transfer. */
/***********************************************************/

using Godot;
using System;

public partial class ZonePortal : Node2D
{
    [Export]
    public string ConnectedScene { get; private set; }
    
    [Export]
    public Area2D LoadZone { get; private set; }
    [Export]
    public Node2D SpawnPoint { get; private set; }

    [Signal]
    public delegate void EnteredPortalEventHandler(ZonePortal signalingPortal);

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
        LoadZone.BodyEntered += OnPlayerEntered;
    }

    /*************************************************************************/
	/* */
	/* Function name: OnPlayerEntered */
	/* Description: Emits a signal upon player entry to transfer to next scene. */
	/* Parameters: Node2D enteringBody - the object entering the portal. */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void OnPlayerEntered(Node2D enteringBody)
    {
        GD.Print(LoadZone.GlobalPosition + " " + enteringBody.GlobalPosition);
        EmitSignal(SignalName.EnteredPortal, this);
    }
}

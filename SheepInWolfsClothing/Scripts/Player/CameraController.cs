/************************************************************/
/* Author: Prof Jackslitch */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof. Jackslitch */
/* Assignment: Solo Project */
/* Filename: CameraController.cs */
/* Purpose: Controls the camera. */
/***********************************************************/

using Godot;
using System;

public partial class CameraController : Camera2D
{
	[Export]
	private CharacterController _trackedTarget;

    [Export]
    private GameManager _gameManager;

    [Export]
    private Area2D _cameraZone;

    /*************************************************************************/
	/* */
	/* Function name: _Ready */
	/* Description: Ran to intialize a scene. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public override void _Ready()
	{
        ProcessMode = ProcessModeEnum.Always;
    }

    /*************************************************************************/
	/* */
	/* Function name: _Process */
	/* Description: Ran every frame. */
	/* Parameters: double delta - time between frames */
	/* Return Value: none */
	/* */
	/************************************************************************/    
    public override void _Process(double delta)
	{
		Vector2 lastPosition = this.Position;
		Vector2 desiredPosition = _trackedTarget.Position;

        this.Position = desiredPosition;
    }

    /*************************************************************************/
	/* */
	/* Function name: SwitchZone */
	/* Description: Sets the camera's boundries based on the inputted area. */
	/* Parameters: Area 2D ncameraZone - cameraZone to set the camera 
    limits. */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void SwitchZone(Area2D ncameraZone)
    {
        this.LimitLeft = (int)(ncameraZone.Position.X - ncameraZone.GetChild<CollisionShape2D>(0).GetShape().GetRect().Size.X / 2);
        this.LimitRight = (int)(ncameraZone.Position.X + ncameraZone.GetChild<CollisionShape2D>(0).GetShape().GetRect().Size.X / 2);
        this.LimitTop = (int)(ncameraZone.Position.Y - ncameraZone.GetChild<CollisionShape2D>(0).GetShape().GetRect().Size.Y / 2);
        this.LimitBottom = (int)(ncameraZone.Position.Y + ncameraZone.GetChild<CollisionShape2D>(0).GetShape().GetRect().Size.Y / 2);

    }
}
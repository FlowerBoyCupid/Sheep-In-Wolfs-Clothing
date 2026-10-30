/************************************************************/
/* Author: Prof. Jackslitch */
/* Modified by: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 23, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: PlayerAnimationController.cs */
/* Last Modified: October 26, 2026 */
/* Version: 0.3.1.2 */
/* Previous Version: 0.1.0.0 */
/* Purpose: Handles player animation. */
/* Version Changes: Renamed variables to match standard and
fixed a bug where charge start would be skipped. */
/***********************************************************/

// Spent a ton of time messing around to attempt to fix a charge timing issue only to figure only apparentally the animations going into ChargeStart need to be at sync 
// legimately just like a hour+ of bashing my head against a wall so awesome

using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public partial class PlayerAnimationController : AnimationTree
{
	[Export]
	private CharacterController _playerController;

	public bool XisMoving;

	public float FreefallThresholdVelocity = CharacterController.PixelsPerMeter * 4f;

	public float YmovementSpeed;

	public bool IsGrounded;

	public bool IsJumping;
	public bool IsCharging = false;
	public bool IsChargingStopped = false; 
	public bool IsChargeRunning = false;
	public bool FakeAss = false;


	/*************************************************************************/
	/* */
	/* Function name: _EnterTree */
	/* Description: Called upon the node entering the tree for the first time. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public override void _EnterTree()
	{
		_playerController.StartedJump += StartJump;
		_playerController.StartedCharge += StartCharge;
		_playerController.ReleasedCharge += ReleaseCharge;
		_playerController.StoppedChargeRun += StopCharge;
	}

	/*************************************************************************/
	/* */
	/* Function name: _ExitTree */
	/* Description: Called upon the node exiting the tree. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public override void _ExitTree()
	{
		_playerController.StartedJump -= StartJump;
		_playerController.StartedCharge -= StartCharge;
		_playerController.ReleasedCharge -= ReleaseCharge;
		_playerController.StoppedChargeRun -= StopCharge;
	}

    public override void _PhysicsProcess(double delta)
    {
        AnimationNodeStateMachinePlayback currentAnimationState = (AnimationNodeStateMachinePlayback) Get("parameters/playback");

		GD.Print(currentAnimationState.GetCurrentNode() + " " + currentAnimationState.GetCurrentLength());
    }

	/*************************************************************************/
	/* */
	/* Function name: _Process */
	/* Description: Called every frame. */
	/* Parameters: double delta - time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public override void _Process(double delta)
	{
		XisMoving = _playerController.Velocity.X != 0;
		YmovementSpeed = _playerController.Velocity.Y;

		IsChargeRunning = _playerController.IsCharging;

		if (XisMoving)
		{
			this.Set("parameters/Idle/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/Walk/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/JumpReady/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/JumpAscend/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/JumpPeak/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/JumpDescend/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/ChargeStart/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/ChargeReady/blend_position", _playerController.Velocity.Normalized().X);
			this.Set("parameters/ChargeRun/blend_position", _playerController.Velocity.Normalized().X);
		}

		IsGrounded = _playerController.IsOnFloor();
		
		if (IsGrounded)
		{
			IsJumping = false;
			IsChargingStopped = false;
		}
	}

	/*************************************************************************/
	/* */
	/* Function name: StartJump */
	/* Description: Called whenever a jump is started. */
	/* Parameters: double delta - time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void StartJump()
	{
		IsJumping = true;
	}

	/*************************************************************************/
	/* */
	/* Function name: StartCharge */
	/* Description: Called every whnever a charge is started. */
	/* Parameters: double delta - time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void StartCharge()
	{
		IsCharging = true;
	}

	/*************************************************************************/
	/* */
	/* Function name: ReleaseCharge */
	/* Description: Called when the charge button is released. */
	/* Parameters: double delta - time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void ReleaseCharge()
	{
		IsCharging = false;
	}

	/*************************************************************************/
	/* */
	/* Function name: StopCharge */
	/* Description: Called whenever charge running stops. */
	/* Parameters: double delta - time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void StopCharge()
	{
		IsChargingStopped = true;
	}

}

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
/* Last Modified: November 6, 2026 */
/* Version: 1.0.1.3 */
/* Previous Version: 0.4.0.0 */
/* Purpose: Handles player animation and audio. */
/* Version Changes: Added function blocks for functions lacking
them and removed now unused IsChargeRunStopped() due to animation
tree rework. */
/***********************************************************/

// Spent a ton of time messing around to attempt to fix a charge timing issue only to figure only apparentally the animations going into ChargeStart need to be at sync 
// legimately just like a hour+ of bashing my head against a wall so awesome

using Godot;
using System;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public partial class PlayerAnimationController : AnimationTree
{
	[Export]
	private CharacterController _playerController;

	[Export]
	private AudioStream _walkingAudio;
	[Export]
	private AudioStream _chargingAudio;

	public bool XisMoving;

	public float FreefallThresholdVelocity = CharacterController.PixelsPerMeter * 12f;

	public float YmovementSpeed;

	public bool IsGrounded;

	public bool IsJumping;
	public bool IsCharging = false;
	public bool IsChargeRunning = false;

	private bool _walkingPlayerFinished = true;
	private bool _chargeRunningPlayerFinished = true;

	private OneshotAudio _walkingPlayer;
	private OneshotAudio _chargeRunningPlayer;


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
		// For debug
		//GD.Print("Charging: " + IsCharging);
		//GD.Print("Running: " + IsChargeRunning);
		//GD.Print("Jumping: " + IsJumping);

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
			IsJumping = false;

		// https://www.reddit.com/r/godot/comments/v1kvv2/how_to_get_the_name_of_current_playing_animation/
		// Author: u/Druvsaft
		// Date Acessed: 10/30/26
		AnimationNodeStateMachinePlayback currentAnimationState = (AnimationNodeStateMachinePlayback) Get("parameters/playback");

		// GD.Print("Current Animation: " + currentAnimationState.GetCurrentNode());

		// If charge button released and player is ready to charge, start charging
		if (currentAnimationState.GetCurrentNode() == "ChargeReady" && !IsCharging)
			_playerController.StartChargeRun();

		if (currentAnimationState.GetCurrentNode() == "Walk" && _walkingPlayerFinished)
		{
			// If noise is playing, terminate other noises
			if (!_chargeRunningPlayerFinished)
			{
				GetNode<OneshotAudio>("chargeRunningPlayer").TerminateObject();

				ChargeRunningPlayerFinished();
			}

			OneshotAudio walkingPlayer = new OneshotAudio();

            AddChild(walkingPlayer);

            walkingPlayer.InitializeObject(_walkingAudio, "SFX", "walkingPlayer");
			walkingPlayer.Finished += WalkingPlayerFinished;

			_walkingPlayerFinished = false;
		}
		else if (currentAnimationState.GetCurrentNode() == "ChargeRun" && _chargeRunningPlayerFinished)
		{
			// If noise is playing, terminate other noises
			if (!_walkingPlayerFinished)
			{
				GetNode<OneshotAudio>("walkingPlayer").TerminateObject();

				WalkingPlayerFinished();
			}

			OneshotAudio chargeRunningPlayer = new OneshotAudio();

            AddChild(chargeRunningPlayer);

            chargeRunningPlayer.InitializeObject(_chargingAudio, "SFX", "chargeRunningPlayer");
			chargeRunningPlayer.Finished += ChargeRunningPlayerFinished;

			_chargeRunningPlayerFinished = false;
		}
		else if (currentAnimationState.GetCurrentNode() != "Walk" && !_walkingPlayerFinished)
		{
			GetNode<OneshotAudio>("walkingPlayer").TerminateObject();

			WalkingPlayerFinished();
		}
		else if (currentAnimationState.GetCurrentNode() != "ChargeRun" && !_chargeRunningPlayerFinished)
		{
			GetNode<OneshotAudio>("chargeRunningPlayer").TerminateObject();

			ChargeRunningPlayerFinished();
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
	/* Function name: WalkingPlayerFinished() */
	/* Description: Called when the walking player audio has finished. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void WalkingPlayerFinished()
	{
		_walkingPlayerFinished = true;
	}

	/*************************************************************************/
	/* */
	/* Function name: ChargeRunningPlayerFinished() */
	/* Description: Called when the charge running player audio has finished. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void ChargeRunningPlayerFinished()
	{
		_chargeRunningPlayerFinished = true;
	}
}

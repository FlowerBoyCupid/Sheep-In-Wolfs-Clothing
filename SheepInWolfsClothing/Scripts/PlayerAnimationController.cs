// Modified 10/26/26

using Godot;
using System;
using System.Threading.Tasks;

public partial class PlayerAnimationController : AnimationTree
{
	[Export]
	private CharacterController _playerController;

	public bool xisMoving;

	public float FreefallThresholdVelocity = CharacterController.PixelsPerMeter * 4;
	public float FallingThresholdVelocity = CharacterController.PixelsPerMeter * 10f;

	public float ymovementSpeed;

	public bool isGrounded;

	public bool isJumping;
	public bool isCharging = false;
	public bool isChargingStopped = false; 
	public bool isChargeRunning = false;


	// Called when the node enters the scene tree for the first time.
	public override void _EnterTree()
	{
		_playerController.StartedJump += StartJump;
		_playerController.StartedCharge += StartCharge;
		_playerController.ReleasedCharge += ReleaseCharge;
		_playerController.StoppedChargeRun += StopCharge;
	}
	public override void _ExitTree()
	{
		_playerController.StartedJump -= StartJump;
		_playerController.StartedCharge -= StartCharge;
		_playerController.ReleasedCharge -= ReleaseCharge;
		_playerController.StoppedChargeRun -= StopCharge;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		xisMoving = _playerController.Velocity.X != 0;
		ymovementSpeed = _playerController.Velocity.Y;

		isChargeRunning = _playerController.isCharging;

		if (xisMoving)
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

		isGrounded = _playerController.IsOnFloor();
		
		if (isGrounded)
		{
			isJumping = false;
			isChargingStopped = false;
		}
	}

	public void StartJump()
	{
		isJumping = true;
	}

	public void StartCharge()
	{
		isCharging = true;
	}

	public void ReleaseCharge()
	{
		isCharging = false;
	}

	public void StopCharge()
	{
		isChargingStopped = true;
	}
}

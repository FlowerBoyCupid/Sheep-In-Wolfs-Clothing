// Modified 10/26/26
// v 0.1.0.0

using Godot;
using System;
using System.Threading.Tasks;

public partial class CharacterController : CharacterBody2D
{
	[Signal]
	public delegate void EnteredZoneEventHandler(Area2D cameraZone);

	[Signal]
	public delegate void StartedJumpEventHandler();

	[Signal]
	public delegate void StartedChargeEventHandler();
	[Signal]
	public delegate void ReleasedChargeEventHandler();

	[Signal]
	public delegate void StoppedChargeRunEventHandler();

	[Export]
	private PlayerAnimationController _animationHandler;

	public const float PixelsPerMeter = 16;
	public const float MHorizonalSpeed = 10f;
	public const float ChargeHorizontalSpeed = 20f;
	public const float JumpVelocity = -25f;
	private const float ChargeJumpVelocity = -35f;

	private float _horizontalDirection = 0f;
	private float _facingDirection = -1f;

	private bool _isJumpPressed = false;
	private bool _isChargePressed = false;
	
	private bool _movementLocked = false;

	public bool isCharging {get; private set;}

	private Timer _jumpFrameBufferTimer;
	private Timer _chargeFrameBufferTimer;
	private Timer _chargeDelayTimer;

	public override void _Ready()
	{
		_jumpFrameBufferTimer = GetNode<Timer>("JumpFrameBufferTimer");
		_chargeFrameBufferTimer = GetNode<Timer>("ChargeFrameBufferTimer");
	}


	public override void _PhysicsProcess(double delta)
	{
		Vector2 previousVelocity = this.Velocity;
		Vector2 currentVelocity = new Vector2(0, previousVelocity.Y);

		if (_horizontalDirection != 0)
			_facingDirection = _horizontalDirection;

		// Movement if not charging
		if (!isCharging)
		{
			_horizontalDirection = 0;

			if (Input.IsActionPressed("MoveRight"))
			{
				_horizontalDirection += 1;
			}
			if (Input.IsActionPressed("MoveLeft"))
			{
				_horizontalDirection -= 1;
			}

			currentVelocity.X = _horizontalDirection * PixelsPerMeter * MHorizonalSpeed;
		}
		else
			currentVelocity.X = _facingDirection * PixelsPerMeter * ChargeHorizontalSpeed;

		// Add the gravity.
		if (!IsOnFloor())
		{
			// Custom Arc
			if (currentVelocity.Y < -1 * PixelsPerMeter)
			{
				currentVelocity += GetGravity() * (float)delta;
			}
			else if (currentVelocity.Y <= 1 * PixelsPerMeter)
			{
				currentVelocity += GetGravity() * (float)delta * 0.25f;
			}
			else
			{
				currentVelocity += GetGravity() * (float)delta * 2f;
			}
		}

		if (Input.IsActionJustPressed("Jump"))
		{
			_isJumpPressed = true;

			// Hold the jump input in the frame buffer
			_jumpFrameBufferTimer.Start();
		}

		// Only hold charge input while charge is held
		if (Input.IsActionPressed("Charge"))
		{
			// do not restart timer if charge is already pressed
			if (!_isChargePressed)
				_chargeFrameBufferTimer.Start();
			
			_isChargePressed = true;
		}
		else
		{
			_isChargePressed = false;
			_movementLocked = false;

			_chargeFrameBufferTimer.Stop();

			EmitSignal(SignalName.ReleasedCharge);
		}

		// Handle Jump
		if (_isJumpPressed && IsOnFloor() && !_movementLocked)
		{
			if (!isCharging)
				currentVelocity.Y = JumpVelocity * PixelsPerMeter;
			else
				currentVelocity.Y = ChargeJumpVelocity * PixelsPerMeter;

			EmitSignal(SignalName.StartedJump);
		}

		// Handle charge start
		if (_isChargePressed && IsOnFloor() && !_movementLocked)
		{
			_movementLocked = true;
			EmitSignal(SignalName.StartedCharge);
		}
		
		Velocity = currentVelocity;

		// If lost velocity (by colliding with a wall), cancel charge
		// Timer prevents charge from immediately being cancelled
		if (IsOnWall())
		{	
			isCharging = false;

			EmitSignal(SignalName.StoppedChargeRun);
		}

		if (!_movementLocked)
			MoveAndSlide();
	}

	// When frame buffer timer stops, input expires
	public void OnJumpFrameBufferTimeout()
	{
		_isJumpPressed = false;
	}

	public void OnChargeFrameBufferTimeout()
	{
		_isChargePressed = false;
	}

	public void StartChargeRun()
	{
		isCharging = true;
	}
}



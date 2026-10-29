// Modified 10/29/26
// v 0.2.1.0
// Previous: v 0.2.0.0
// Fixed bugs related to detecting non-existent tiles 

using Godot;
using System;
using System.Net;
using System.Numerics;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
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
	public const float JumpVelocity = -25f;

	public const float ChargeInitialOffset = 2.5f;

	public const float MaxChargeJumpVelocity = -35f;
	public const float MaxChargeHorizontalVelocity = 20f;

	public const float ChargeAcceleration = .05f;
	public const float ChargeJumpAcceleration = .05f;

	private float _currentChargeHorizontalVelocity = MHorizonalSpeed + ChargeInitialOffset;
	private float _currentChargeJumpVelocity = JumpVelocity - ChargeInitialOffset;

	private float _horizontalDirection = 0f;
	private float _facingDirection = -1f;

	private bool _isJumpPressed = false;
	private bool _isChargePressed = false;
	
	private bool _movementLocked = false;

	public bool isCharging {get; private set;}

	private Timer _jumpFrameBufferTimer;
	private Timer _chargeFrameBufferTimer;

	private ShapeCast2D _playerRaycast;

	private AnimatedSprite2D _playerSprite;


	public override void _Ready()
	{
		_jumpFrameBufferTimer = GetNode<Timer>("JumpFrameBufferTimer");
		_chargeFrameBufferTimer = GetNode<Timer>("ChargeFrameBufferTimer");
		_playerRaycast = GetNode<ShapeCast2D>("ShapeCast2D");
		_playerSprite = GetNode<AnimatedSprite2D>("BodySprite");
	}

	public override void _PhysicsProcess(double delta)
	{
		// Godot yelled me unless I did this????
		Godot.Vector2 previousVelocity = this.Velocity;
		Godot.Vector2 currentVelocity = new Godot.Vector2(0, previousVelocity.Y);

		// Movement if not charging
		if (!isCharging)
		{
			_horizontalDirection = 0;

			if (Input.IsActionPressed("MoveRight"))
			{
				_horizontalDirection += 1;
				_facingDirection = 1;
			}
			if (Input.IsActionPressed("MoveLeft"))
			{
				_horizontalDirection -= 1;
				_facingDirection = -1;
			}

			currentVelocity.X = _horizontalDirection * PixelsPerMeter * MHorizonalSpeed;
		}
		else
		{
			if (_currentChargeHorizontalVelocity < MaxChargeHorizontalVelocity)
				_currentChargeHorizontalVelocity += ChargeAcceleration;
			
			if (_currentChargeJumpVelocity > MaxChargeJumpVelocity)
				_currentChargeJumpVelocity -= ChargeJumpAcceleration;

			currentVelocity.X = _facingDirection * PixelsPerMeter * _currentChargeHorizontalVelocity;
		}

		
		if (_playerSprite.FlipH)
		{
			_playerRaycast.Rotation = Math.Abs(_playerRaycast.Rotation);
			//_playerBreakableBox.RotationDegrees = 0;
		}
		else
		{
			_playerRaycast.Rotation = -(Math.Abs(_playerRaycast.Rotation));
			//_playerBreakableBox.RotationDegrees = 180;
		}

		CheckForRaycast();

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
				currentVelocity.Y = _currentChargeJumpVelocity * PixelsPerMeter;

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

			_currentChargeHorizontalVelocity = MHorizonalSpeed + ChargeInitialOffset;

			EmitSignal(SignalName.StoppedChargeRun);
		}

		if (!_movementLocked)
		{
			MoveAndSlide();
		}

		CheckForCollision();
	}

	private void CheckForCollision()
	{
		// https://docs.godotengine.org/en/stable/classes/class_kinematiccollision2d.html
		// Date Accessed: 10/29/26
		var collider = GetLastSlideCollision().GetCollider();

		if (collider != null && collider.IsClass("TileMapLayer"))
		{
			TileMapLayer tileMapLayer = (TileMapLayer) collider;

			Vector2I cellLocation = tileMapLayer.LocalToMap(GetLastSlideCollision().GetPosition());

			TileData currentTile = tileMapLayer.GetCellTileData(cellLocation);
				
			// Get Custom Data: https://docs.godotengine.org/en/stable/classes/class_tiledata.html#class-tiledata-method-get-custom-data
			// Date Accessed: 10/28/26
			if (currentTile != null && (bool) currentTile.GetCustomData("danger"))
			{
				Visible = false;
				// Reload the current level if danger encountered
				GetTree().ReloadCurrentScene();
			}
		}
	}

	//! Might be better as an area 2D
	private void CheckForRaycast()
	{
		// Raycast2D Node: https://docs.godotengine.org/en/stable/classes/class_raycast2d.html#class-raycast2d
		// Date Accessed: 10/28/26

		// Shapecast2D Node: https://docs.godotengine.org/en/3.6/classes/class_shapecast.html
		// Date Accessed: 10/29/26 (Thought this would be more flexibe)

		// Idea for raycast tile detection approach: https://www.reddit.com/r/godot/comments/ed09de/is_there_a_way_to_raycast_to_a_tilemap/
		// Author: u/soenke amd u/NutSpreadMan
		// Date Accessed: October 28 2026

		int collisionCount = _playerRaycast.GetCollisionCount();

		if (collisionCount == 0)
			return;

		// If raycast is colliding
		for (int n = 0; n < collisionCount; n++)
		{
			// By a bit of tinkering, I was able to find out variables can be stored as nondescript vars
			// that retain their unique class data (neat!)
			var collider = _playerRaycast.GetCollider(n);

			// Is Class: https://docs.godotengine.org/en/stable/classes/class_object.html#class-object-method-is-class
			// Date Accesssed: 10/28/26
			
			if (collider != null && collider.IsClass("TileMapLayer"))
			{
				TileMapLayer tileMapLayer = (TileMapLayer) collider;

				// TileMapLayer functions: https://docs.godotengine.org/en/stable/classes/class_tilemaplayer.html
				// Date Accessed: 10/28/26
				
				Vector2I cellLocation = tileMapLayer.LocalToMap(_playerRaycast.GetCollisionPoint(n));

				GD.Print(cellLocation);

				TileData currentTile = tileMapLayer.GetCellTileData(cellLocation);
				
				// Get Custom Data: https://docs.godotengine.org/en/stable/classes/class_tiledata.html#class-tiledata-method-get-custom-data
				// Date Accessed: 10/28/26
				if (currentTile != null && (bool) currentTile.GetCustomData("breakable") && _currentChargeHorizontalVelocity >= MaxChargeHorizontalVelocity)
				{
					tileMapLayer.EraseCell(cellLocation);

					// Erase cell below as well
					if (tileMapLayer.GetCellTileData(cellLocation - new Vector2I(0, 1)) != null)
						tileMapLayer.EraseCell(cellLocation -  new Vector2I(0, 1));
				}
			}
		}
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

	// Called via animation: https://www.reddit.com/r/godot/comments/dccx3e/calling_functions_in_animations/
	// Author: u/golddotasksquestions
	// Date Accessed: 10/28/26
	public void StartChargeRun()
	{
		isCharging = true;
	}
}



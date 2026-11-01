/************************************************************/
/* Author: Prof. Jackslitch */
/* Modified by: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 23, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: CharacterController.cs */
/* Last Modified: October 31, 2026 */
/* Version: 0.4.1.2 */
/* Previous Version: 0.4.1.1 */
/* Purpose: Handles the player control and it's collisions. */
/* Version Changes: IM GOING TO GO INSANE. IT SHOULD BE FIXED
NOW FINALLY. SOME COLLISION IS NOW HANDLED BY SHAPECAST. */
/***********************************************************/

using Godot;
using System;
using System.Diagnostics;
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

	public const float PixelsPerMeter = 16;
	public const float MHorizonalSpeed = 10f;
	public const float JumpVelocity = -25f;

	public const float ChargeInitialOffset = 2.5f;

	public const float MaxChargeJumpVelocity = -35f;
	public const float MaxChargeHorizontalVelocity = 20f;

	public const float ChargeAcceleration = .1f;
	public const float ChargeJumpAcceleration = .1f;

	private float _currentChargeHorizontalVelocity = MHorizonalSpeed + ChargeInitialOffset;
	private float _currentChargeJumpVelocity = JumpVelocity - ChargeInitialOffset;

	private float _horizontalDirection = 0f;
	private float _facingDirection = -1f;

	private bool _isJumpPressed = false;
	private bool _isChargePressed = false;
	
	private bool _movementLocked = false;

	public bool IsCharging {get; private set;}

	private Timer _jumpFrameBufferTimer;
	private Timer _chargeFrameBufferTimer;

	private ShapeCast2D _playerRaycast;

	private AnimatedSprite2D _playerSprite;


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
		_jumpFrameBufferTimer = GetNode<Timer>("JumpFrameBufferTimer");
		_chargeFrameBufferTimer = GetNode<Timer>("ChargeFrameBufferTimer");
		_playerRaycast = GetNode<ShapeCast2D>("ShapeCast2D");
		_playerSprite = GetNode<AnimatedSprite2D>("BodySprite");
	}

	/*************************************************************************/
	/* */
	/* Function name: _PhysicsProcess */
	/* Description: Ran every physics tick. */
	/* Parameters: double delta - the time between frames. */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public override void _PhysicsProcess(double delta)
	{
		// Godot yelled me unless I did this????
		Godot.Vector2 previousVelocity = this.Velocity;
		Godot.Vector2 currentVelocity = new Godot.Vector2(0, previousVelocity.Y);

		// Movement if not charging
		if (!IsCharging)
		{
			// facing direction is never reset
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
			// Accelerate player until they reach max charge velocity
			if (_currentChargeHorizontalVelocity < MaxChargeHorizontalVelocity)
				_currentChargeHorizontalVelocity += ChargeAcceleration;
			
			if (_currentChargeJumpVelocity > MaxChargeJumpVelocity)
				_currentChargeJumpVelocity -= ChargeJumpAcceleration;

			// Use last facing direction before charge started
			currentVelocity.X = _facingDirection * PixelsPerMeter * _currentChargeHorizontalVelocity;
		}

		// Rotate raycast to match player direction
		if (_playerSprite.FlipH)
			_playerRaycast.Rotation = Math.Abs(_playerRaycast.Rotation);
		else
			_playerRaycast.Rotation = -(Math.Abs(_playerRaycast.Rotation));
		
		// Check raycast collision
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
			if (!IsCharging)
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

		if (!_movementLocked)
		{
			MoveAndSlide();
		}
		
		if (GetLastSlideCollision != null)
			CheckForCollision();
	}

	/*************************************************************************/
	/* */
	/* Function name: CheckForCollision */
	/* Description: Checks for collision with player. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	private void CheckForCollision()
	{
		var collider = GetLastSlideCollision().GetCollider();

		if (collider != null)
		{
			if (collider.IsClass("TileMapLayer"))
			{
				TileMapLayer tileMapLayer = (TileMapLayer) collider;

				// TileMapLayer functions: https://docs.godotengine.org/en/stable/classes/class_tilemaplayer.html
				// Date Accessed: 10/28/26
				
				Vector2I cellLocation = tileMapLayer.LocalToMap(tileMapLayer.ToLocal(GetLastSlideCollision().GetPosition()));
				
				// Due to collision point prioritizing the left then the floor (from my testing), to accurately detect
				// left collisions while on the floor, the collision must be offset to the left tile (there is probably
				// a better way to do this but idk man this works I think)
				if (_playerSprite.FlipH && IsOnFloor())
					cellLocation -= new Vector2I(1, 1);

				TileData currentTile = tileMapLayer.GetCellTileData(cellLocation);

				if ((bool) currentTile.GetCustomData("danger"))
					GetTree().ReloadCurrentScene();
			}
		}
	}

	//! Might be better as an area 2D
	/*************************************************************************/
	/* */
	/* Function name: CheckForRaycast */
	/* Description: Checks shapeCast countinually to see objects in front of
	the player. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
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
			
			// If collider is a tilemap
			if (collider != null && collider.IsClass("TileMapLayer"))
			{
				TileMapLayer tileMapLayer = (TileMapLayer) collider;

				// TileMapLayer functions: https://docs.godotengine.org/en/stable/classes/class_tilemaplayer.htmlall
				// Date Accessed: 10/28/26
				
				Vector2I cellLocation = tileMapLayer.LocalToMap(tileMapLayer.ToLocal(_playerRaycast.GetCollisionPoint(n)));

				// I thought I didn't need this but now I do so uh sure
				if (_playerSprite.FlipH)
					cellLocation -= new Vector2I(1, 0);
				
				GD.Print(cellLocation);

				TileData currentTile = tileMapLayer.GetCellTileData(cellLocation);
				
				// Get Custom Data: https://docs.godotengine.org/en/stable/classes/class_tiledata.html#class-tiledata-method-get-custom-data
				// Date Accessed: 10/28/26

				// If player has charged to max and tile detected is breakable
				if (IsCharging)
				{
					if (currentTile != null && (bool) currentTile.GetCustomData("breakable"))
						tileMapLayer.EraseCell(cellLocation);
					// Attempt to erase above tile as well
					if (tileMapLayer.GetCellTileData(cellLocation - new Vector2I(0, 1)) != null && (bool) tileMapLayer.GetCellTileData(cellLocation - new Vector2I(0, 1)).GetCustomData("breakable"))
						tileMapLayer.EraseCell(cellLocation - new Vector2I(0, 1));
					// and below...
					if (tileMapLayer.GetCellTileData(cellLocation + new Vector2I(0, 1)) != null && (bool) tileMapLayer.GetCellTileData(cellLocation + new Vector2I(0, 1)).GetCustomData("breakable"))
						tileMapLayer.EraseCell(cellLocation + new Vector2I(0, 1));
					
					if (IsOnWall())
					{
						IsCharging = false;

						_currentChargeHorizontalVelocity = MHorizonalSpeed + ChargeInitialOffset;
						_currentChargeJumpVelocity = JumpVelocity + ChargeInitialOffset;

						EmitSignal(SignalName.StoppedChargeRun);
					}
				}
			}
		}
	}

	/*************************************************************************/
	/* */
	/* Function name: OnJumpFrameBufferTimeout */
	/* Description: Ran upon the jump frame buffer timeouts. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void OnJumpFrameBufferTimeout()
	{
		_isJumpPressed = false;
	}

	/*************************************************************************/
	/* */
	/* Function name: OnChargeFrameBufferTimeout */
	/* Description: Ran upon the charge frame buffer timeouts. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/

	public void OnChargeFrameBufferTimeout()
	{
		_isChargePressed = false;
	}

	// Called via animation: https://www.reddit.com/r/godot/comments/dccx3e/calling_functions_in_animations/
	// Author: u/golddotasksquestions
	// Date Accessed: 10/28/26

	/*************************************************************************/
	/* */
	/* Function name: StartChargeRun */
	/* Description: Ran whenever charge run animation starts. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
	public void StartChargeRun()
	{
		IsCharging = true;
	}

	// Old CheckCollision()
	/* https://docs.godotengine.org/en/stable/tutorials/physics/using_character_body_2d.html
		// Date Accessed: 10/31/26
		for (int n = 0; n < GetSlideCollisionCount(); n++)
		{
			var collider = GetSlideCollision(n).GetCollider();
			
			TileData currentTile;
			Vector2I cellLocation;
			TileMapLayer tileMapLayer;

			// Check if collider tile map, if so get collided tile
			if (collider != null && collider.IsClass("TileMapLayer"))
			{
				tileMapLayer = (TileMapLayer) collider;

				cellLocation = tileMapLayer.LocalToMap(GetSlideCollision(n).GetPosition());

				if (_playerSprite.FlipH)
					cellLocation -= new Vector2I(1, 0);

				currentTile = tileMapLayer.GetCellTileData(cellLocation);

				// Get Custom Data: https://docs.godotengine.org/en/stable/classes/class_tiledata.html#class-tiledata-method-get-custom-data
				// Date Accessed: 10/28/26
				if (currentTile != null && (bool) currentTile.GetCustomData("danger"))
				{
					Visible = false;

					// Reload the current level if danger encountered (ie. spikes)
					GetTree().ReloadCurrentScene();
				}
				else if (currentTile == null)
					return;
			}
			else
				return;

			// If lost velocity (by colliding with a wall), cancel charge
			// Timer prevents charge from immediately being cancelled
			if (IsOnWall())
			{	
				if ((bool) currentTile.GetCustomData("breakable"))
				{
					return;
				}

				
			}*/
}



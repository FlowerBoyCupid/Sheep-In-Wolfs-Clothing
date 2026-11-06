/************************************************************/
/* Author: Prof. Jackslitch */
/* Modified by: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 23, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: GameManager.cs */
/* Last Modified: November 1, 2026 */
/* Version: 0.5.1.0 */
/* Previous Version: 0.5.0.0 */
/* Purpose: Handles the loading objects between scenes. */
/* Version Changes: Added functionality for reloading the
current scene. */
/***********************************************************/

using Godot;
using System;
using System.Linq;
using System.Xml;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;

public partial class GameManager : Node2D
{
    [Export]
    private PauseHandler _pauseScreen;

    [Export]
    private WinScreen _winScreen;

    [Export]
    private LoadManager _loadManager;

    [Export]
    private Node2D _zonesContainer;

    [Export]
    private CharacterController _playerController;
    
    [Export]
    private CameraController _cameraController;

    [Export]
    private string _mainMenuPathName;

    private PackedScene _mainMenu;

    private MapZone _activeZone;

    private Node2D _spawnPoint;

    [Export]
    private string _startingSceneName;

    private string _previousScene;
    private string _activeSceneName;

    private bool _reloadingScene = false;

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
        _loadManager.LoadedLevel += SwapActiveLevel;
        _loadManager.FinishedProcess += EndLoadingZone;

        _playerController.RespawnPlayer += ReloadCurrentScene;

        _mainMenu = ResourceLoader.Load<PackedScene>(_mainMenuPathName);

        BeginLoadingZone(_startingSceneName);
    }

    /*************************************************************************/
	/* */
	/* Function name: ExitToMainMenu */
	/* Description: Exits the scene to the main menu. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void ExitToMainMenu()
    {
        // Unpause the game
        //! This might be risky to do but we can just trust this function is only called
        // at adequate times and the scene switches fast enough
        GetTree().Paused = false;

        if (_mainMenu != null)
			GetTree().ChangeSceneToPacked(_mainMenu);
		else
			GD.PrintErr("Main menu not found");
    }

    /*************************************************************************/
	/* */
	/* Function name: ReloadCurrentScene() */
	/* Description: Reloads the current scene. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void ReloadCurrentScene()
    {
        _reloadingScene = true;

        BeginLoadingZone(_activeSceneName);
    }

    /*************************************************************************/
	/* */
	/* Function name: SwapActiveLevel */
	/* Description: Swaps the active level to the inputted level. */
	/* Parameters: Resource loadedLevel - the level to be swapped to */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void SwapActiveLevel(Resource loadedLevel)
    {
        // This is causing collision problems, fixed using async methods
        MapZone nouveauZone = (MapZone)((PackedScene)loadedLevel).Instantiate();

        _zonesContainer.AddChild(nouveauZone);

        if (_activeZone != null)
        {
            if (!_reloadingScene)
                _previousScene = _activeZone.SceneFilePath;
            else
                _reloadingScene = false;

            _activeZone.EnteredPortal -= BeginLoadingZone;
            _activeZone.QueueFree();

            _spawnPoint = null;

            foreach (ZonePortal zonePortal in nouveauZone.ZonePortals)
            {
                // Connect the spawn point to the corresponding portal
                if (zonePortal.ConnectedScene == _previousScene)
                {
                    _spawnPoint = zonePortal.SpawnPoint;

                    break;
                }
            }
            // Debugging
            if (_spawnPoint == null)
            {
                GD.Print("Disaster");
            }
        }
        else
        {
            //! Relies on the premise that at least one zone portal exists
            _spawnPoint = nouveauZone.ZonePortals[0].SpawnPoint;
        }


        _activeZone = nouveauZone;
        _activeZone.EnteredPortal += BeginLoadingZone;
        _cameraController.SwitchZone(_activeZone.CameraZone);
        _playerController.GlobalPosition = _spawnPoint.GlobalPosition;
    }

    /*************************************************************************/
	/* */
	/* Function name: HidePlayer */
	/* Description: Hides the player. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void HidePlayer()
    {
        _playerController.Visible = false;
    }

    /*************************************************************************/
	/* */
	/* Function name: BeginLoadingZone */
	/* Description: Begins the loading process for the inputted scene. */
	/* Parameters: string anticipatedScene - the path of the scene to be 
    loaded. */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public async void BeginLoadingZone(string anticipatedScene)
    {
        _playerController.Visible = false;

        GD.Print("Request Send");
        // For one-way portals
        if (anticipatedScene == "")
        {
            _playerController.Visible = true;
            return;
        }

        _activeSceneName = anticipatedScene;

        // Need to do this becasue of the Instantiate Call's mechanics
        //! If more than just the player risks collision, need to rework
        //! Also, hard-coding collision layer sucks, but oh well
        _playerController.SetCollisionLayerValue(2, false);

        _loadManager.BeginLoadProcess(anticipatedScene);
    }

    /*************************************************************************/
	/* */
	/* Function name: EndLoadingZone */
	/* Description: Resolves the loading process after it's completed. */
	/* Parameters: none. */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public async void EndLoadingZone()
    {
        // First frame is that which is called before Physics evaluates
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        // Now we wait until the first Physics step is evaluated
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        // Now we can safely re-enable collision
        _playerController.SetCollisionLayerValue(2, true);

        _playerController.Visible = true;
    }
}

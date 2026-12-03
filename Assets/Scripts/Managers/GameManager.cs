using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// The game manager manages the general progression of the game. 
/// What needs to be called when, distributing the tasks to the other managers 
/// and also contains a few globally useful fields and functions
/// </summary>
public class GameManager : MonoBehaviour
{
    // Field

    /// <summary>
    /// I kept a reference to the player as I don't want it to be a singleton in case we 
    /// do manage multiplayer later
    /// </summary>
    [SerializeField] private Player _playerStats;

    /// <summary>
    /// GameManager is a singleton
    /// </summary>
    private static GameManager _instance;

    /// <summary>
    /// The instance of the current room where the player is
    /// </summary>
    private GameObject _activeRoom;

    /// <summary>
    /// The omnipotent white dice. 
    /// </summary>
    public int WhiteDice;

    // MonoBehavior

    /// <summary>
    /// needs to run after OnEnable, so initialize on start instead of awake like I like
    /// </summary>
    private void Start()
    {
        Init();
    }

    /// <summary>
    /// Create Singleton on Enable
    /// </summary>
    private void OnEnable()
    {
        CreateSingleton();
    }

    /// <summary>
    /// Destroy Singleton on Disable
    /// </summary>
    private void OnDisable()
    {
        DestroySingleton();
    }

    // Misc

    /// <summary>
    /// Initialize the other components that need to be initialized and info from a manager...
    /// Usually, those are managers themselves, but in some rare cases, like BlessingEffect, 
    /// the class handles its own registration. 
    /// 
    /// Init also roll the WhiteDice as it is required quite early on and we don't want every start 
    /// to be the same. 
    /// 
    /// For playtest purpose, this function also sets the original room and enemies, but these will 
    /// be replaced by more complicated functions. 
    /// </summary>
    private void Init()
    {
        RoomManager.Instance.Init();
        WeaponRegisterer.Instance.Init();
        BlessingEffect.Init();

        WhiteDice = RollWhiteDice();
        _playerStats.Init();
        GUIManager.Instance.Init();

        // static for playtest, gonna ranomize the rooms later
        ActiveRoom = RoomManager.Instance.RoomPrefabs[RoomNames.Hexagon];
        CombatManager.Instance.SpawnPlaytestEnemies(ActiveRoom.GetComponent<Room>());
    }

    /// <summary>
    /// Create the singleton instance and prevent the creation of other ones. 
    /// </summary>
    private void CreateSingleton()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Flush the current singleton instance.
    /// </summary>
    private void DestroySingleton()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    /// <summary>
    /// Static fields are kept between scenes, 
    /// so I need to flush them before starting a new game or issues arise. 
    /// </summary>
    public void ClearStaticFields()
    {
        Moveset.Movesets.Clear();
        Weapon.Weapons.Clear();
        BlessingEffect.EffectPerRarity.Clear();

        // Blessing.Blessings.Clear();
    }

    /// <summary>
    /// this returns 6 numbers and can be used raw as indexes
    /// </summary>
    /// <returns>0, 1, 2, 3, 4 or 5</returns>
    public int Roll1d6()
    {
        return UnityEngine.Random.Range(0, 5); 
    }

    /// <summary>
    /// Handles rolling the white dice
    /// </summary>
    /// <returns>0, 1, 2, 3, 4 or 5</returns>
    public int RollWhiteDice()
    {
        // animation
        return Roll1d6();
    }

    /// <summary>
    /// Handles rolling the black dice
    /// </summary>
    /// <returns>0, 1, 2, 3, 4 or 5</returns>
    public int RollBlackDice()
    {
        // animation
        return Roll1d6();
    }

    /// <summary>
    /// Perform an action after a certain number of seconds
    /// </summary>
    /// <param name="action">the action to perform</param>
    /// <param name="sec">how long to wait before performing the action</param>
    /// <returns>waited seconds</returns>
    public IEnumerator DoAfterSeconds(Action action, float sec)
    {
        yield return new WaitForSeconds(sec);

        action();
    }

    // Getters and Setters

    /// <summary>
    /// Singleton instance accessor
    /// </summary>
    public static GameManager Instance
    {
        get
        {
            return _instance;
        }
    }

    /// <summary>
    /// Returns the instance of the room the player is currently in. 
    /// If a new room is set, destroy the current active room instance, 
    /// make a new one from the given prefab and move the player in that room. 
    /// </summary>
    public GameObject ActiveRoom
    {
        get
        {
            return _activeRoom;
        }
        set
        {
            Destroy(_activeRoom);
            _activeRoom = Instantiate(value);
            _playerStats.transform.position = _activeRoom.GetComponent<Room>().PlayerSpawn.transform.position;
        }
    }
}

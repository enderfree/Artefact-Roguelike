using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Field
    [SerializeField] private Player _playerStats;

    private static GameManager _instance;

    private GameObject _activeRoom;

    public int WhiteDice;

    // MonoBehavior
    // need to run after OnEnable
    private void Start()
    {
        Init();
    }

    private void OnEnable()
    {
        CreateSingleton();
    }

    private void OnDisable()
    {
        DestroySingleton();
    }

    // Misc
    private void Init()
    {
        RoomManager.Instance.Init();
        WeaponRegisterer.Instance.Init();
        BlessingEffect.Init();

        WhiteDice = RollWhiteDice();
        _playerStats.Init();
        GUIManager.Instance.Init();

        // static for playtest, gonna ranomize the rooms later
        ActiveRoom = RoomManager.Instance.RoomPrefabs[RoomNames.Shrine];
        CombatManager.Instance.SpawnPlaytestEnemies(ActiveRoom.GetComponent<Room>());
    }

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

    private void DestroySingleton()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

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
    public static GameManager Instance
    {
        get
        {
            return _instance;
        }
    }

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

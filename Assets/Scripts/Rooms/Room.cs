using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Contains the fields all rooms should have
/// </summary>
public class Room : MonoBehaviour
{
    // Fields

    /// <summary>
    /// Room name (use for dict and easy code ref)
    /// </summary>
    [SerializeField] private RoomNames _name;

    /// <summary>
    /// The position at which the player should spawn
    /// </summary>
    [SerializeField] private Transform _playerSpawn;

    /// <summary>
    /// the positions at which the enemies should spawn
    /// </summary>
    [SerializeField] private List<Transform> _enemySpawns;

    // Getters and Setters

    /// <summary>
    /// the name of the room
    /// </summary>
    public virtual RoomNames RoomName
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
        }
    }

    /// <summary>
    /// the location at which the player spawns
    /// </summary>
    public virtual Transform PlayerSpawn
    {
        get
        {
            return _playerSpawn;
        }
        set
        {
            _playerSpawn = value;
        }
    }

    /// <summary>
    /// the locations at which enemies can spawn
    /// </summary>
    public virtual List<Transform> EnemySpawns
    {
        get
        {
            return _enemySpawns;
        }
    }
}

using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This class mostly registers rooms based on prefabs and store them in a dictionary
/// </summary>
public class RoomManager : MonoBehaviour
{
    // Fields

    /// <summary>
    /// The list of room prefabs to be registered
    /// </summary>
    [SerializeField] private List<GameObject> _roomPrefabs;

    /// <summary>
    /// RoomManager is a singleton
    /// </summary>
    private static RoomManager _instance;

    /// <summary>
    /// Dictionary that associates room prefabs with their name for ease of code
    /// </summary>
    public Dictionary<RoomNames, GameObject> RoomPrefabs = new Dictionary<RoomNames, GameObject>();

    // MonoBehavior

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

    // Functions

    /// <summary>
    /// On init, fill the RoomPrefabs dictionary based on the _roomPrefabs list
    /// </summary>
    public void Init()
    {
        foreach (GameObject prefab in _roomPrefabs)
        {
            RoomPrefabs.Add(prefab.GetComponent<Room>().RoomName, prefab);
        }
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

    // Getters and Setters

    /// <summary>
    /// Singleton instance accessor
    /// </summary>
    public static RoomManager Instance
    {
        get
        {
            return _instance;
        }
    }
}

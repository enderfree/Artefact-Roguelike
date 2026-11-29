using UnityEngine;
using System.Collections.Generic;
using System;

public class RoomManager : MonoBehaviour
{
    // Fields
    [SerializeField] private List<GameObject> _roomPrefabs;

    private static RoomManager _instance;

    public Dictionary<RoomNames, GameObject> RoomPrefabs = new Dictionary<RoomNames, GameObject>();

    // MonoBehavior
    private void OnEnable()
    {
        CreateSingleton();
    }

    private void OnDisable()
    {
        DestroySingleton();
    }

    // Functions
    public void Init()
    {
        foreach (GameObject prefab in _roomPrefabs)
        {
            RoomPrefabs.Add(prefab.GetComponent<Room>().RoomName, prefab);
        }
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

    // Getters and Setters
    public static RoomManager Instance
    {
        get
        {
            return _instance;
        }
    }
}

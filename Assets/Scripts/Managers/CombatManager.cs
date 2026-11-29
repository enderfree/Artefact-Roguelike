using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class CombatManager : MonoBehaviour
{
    // Fields
    [SerializeField] private List<GameObject> _playtestPopulation;

    private static CombatManager _instance;

    // Monobehavior
    private void OnEnable()
    {
        CreateSingleton();
    }

    private void OnDisable()
    {
        DestroySingleton();
    }

    // my functions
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

    public void SpawnPlaytestEnemies(Room activeRoom)
    {
        foreach (Transform enemySpawm in activeRoom.EnemySpawns)
        {
            if (_playtestPopulation.Count == 0) break;

            int rand = Random.Range(0, _playtestPopulation.Count);
            Instantiate(_playtestPopulation[rand], enemySpawm.position, enemySpawm.rotation);
            _playtestPopulation.RemoveAt(rand);
        }
    }

    // Getters and Setters
    public static CombatManager Instance
    {
        get
        {
            return _instance;
        }
    }
}

using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This class handles enemy group behavior
/// </summary>
public class CombatManager : MonoBehaviour
{
    // Fields

    /// <summary>
    /// Allows for the enemy population in the playtest room to be modified from the editor
    /// </summary>
    [SerializeField] private List<GameObject> _playtestPopulation;

    /// <summary>
    /// enemies to defeat in order to progress
    /// </summary>
    private List<GameObject> _activeEnemies = new List<GameObject>();

    /// <summary>
    /// CombatManager is a singleton
    /// </summary>
    private static CombatManager _instance;

    // Monobehavior

    /// <summary>
    /// Create Singleton and Subscribe to events on Enable
    /// </summary>
    private void OnEnable()
    {
        CreateSingleton();
        SubscribeToEvents();
    }

    /// <summary>
    /// Unsubscribe to events and Destroy Singleton on Disable
    /// </summary>
    private void OnDisable()
    {
        UnsubscribeFromEvents();
        DestroySingleton();
    }

    // my functions

    /// <summary>
    /// Subscribe to OnEnemyDeath to know when an enemy dies. 
    /// </summary>
    private void SubscribeToEvents()
    {
        Enemy.OnEnemyDeath += OnEnemyDeath;
    }

    /// <summary>
    /// Unsubscribe as to not make duplicate events when the object is reenabled. 
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        Enemy.OnEnemyDeath -= OnEnemyDeath;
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
    /// Spawn the enemies from _playtestPopulation at random spawn points distributed in the active room. 
    /// </summary>
    /// <param name="activeRoom">the room we use for the playtest (the active room will be taken directly from the GameManager in the future)</param>
    public void SpawnPlaytestEnemies(Room activeRoom)
    {
        foreach (Transform enemySpawm in activeRoom.EnemySpawns)
        {
            if (_playtestPopulation.Count == 0) break;

            int rand = Random.Range(0, _playtestPopulation.Count);
            _activeEnemies.Add(Instantiate(_playtestPopulation[rand], enemySpawm.position, enemySpawm.rotation));
            _playtestPopulation.RemoveAt(rand);
        }
    }

    // Events

    /// <summary>
    /// When an enemy dies, remove it from the list of active enemies. 
    /// If the list of active enemy is the empty, start the victory sequence. 
    /// </summary>
    /// <param name="dyingEnemy">who died?</param>
    private void OnEnemyDeath(GameObject dyingEnemy)
    {
        if (_activeEnemies.Remove(dyingEnemy))
        {
            if (_activeEnemies.Count == 0)
            {
                GameManager.Instance.ClearStaticFields();
                GameOverManager.Won = true;
                UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
            }
        }
    }

    // Getters and Setters

    /// <summary>
    /// Singleton instance accessor
    /// </summary>
    public static CombatManager Instance
    {
        get
        {
            return _instance;
        }
    }
}

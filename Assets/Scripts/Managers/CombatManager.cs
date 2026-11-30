using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class CombatManager : MonoBehaviour
{
    // Fields
    [SerializeField] private List<GameObject> _playtestPopulation;

    private List<GameObject> _activeEnemies = new List<GameObject>();

    private static CombatManager _instance;

    // Monobehavior
    private void OnEnable()
    {
        CreateSingleton();

        Enemy.OnEnemyDeath += OnEnemyDeath;
    }

    private void OnDisable()
    {
        DestroySingleton();

        Enemy.OnEnemyDeath -= OnEnemyDeath;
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
            _activeEnemies.Add(Instantiate(_playtestPopulation[rand], enemySpawm.position, enemySpawm.rotation));
            _playtestPopulation.RemoveAt(rand);
        }
    }

    // Events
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
    public static CombatManager Instance
    {
        get
        {
            return _instance;
        }
    }
}

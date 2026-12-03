using UnityEngine;

/// <summary>
/// Weapons need a ton of outside references so I'd rather take it out of the 
/// GameMnager for ease of managing all of those fields
/// </summary>
public class WeaponRegisterer : MonoBehaviour
{
    // Fields

    /// <summary>
    /// Player animator containing the animations related to swinging a sword
    /// </summary>
    [Header("Animators")]
    [SerializeField] private Animator _swordAnimator;

    /// <summary>
    /// test weapon prefab
    /// </summary>
    [Header("Prefabs")]
    [SerializeField] private GameObject _defaultWeaponPrefab;

    /// <summary>
    /// WeaponRegisterer is a singleton
    /// </summary>
    private static WeaponRegisterer _instance;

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
    /// Register movesets and weapons on Init
    /// </summary>
    public void Init()
    {
        RegisterMovesets();
        RegisterWeapons();
    }

    /// <summary>
    /// Register the movesets (they are needed for the weapons)
    /// </summary>
    private void RegisterMovesets()
    {
        // temp to test things before animations are shipped
        new SwordMoveset(_swordAnimator);
        new BowMoveset(null);
    }

    /// <summary>
    /// register the weapons
    /// </summary>
    private void RegisterWeapons()
    {
        // temp to test things before animations are shipped
        new Weapon("Default Sword", WeaponNames.DefaultSword, Moveset.Movesets[MovesetNames.Sword], _defaultWeaponPrefab, 5f);
        new Weapon("Default Bow", WeaponNames.DefaultBow, Moveset.Movesets[MovesetNames.Bow], null, 5f);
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
    public static WeaponRegisterer Instance
    {
        get
        {
            return _instance;
        }
    }
}

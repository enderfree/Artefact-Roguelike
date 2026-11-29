using UnityEngine;

/// <summary>
/// Weapons need a ton of outside references so I'd rather take it out of the 
/// GameMnager for ease of managing all of those fields
/// </summary>
public class WeaponRegisterer : MonoBehaviour
{
    // Fields
    [Header("Animators")]
    [SerializeField] private Animator _swordAnimator;

    [Header("Prefabs")]
    [SerializeField] private GameObject _defaultWeaponPrefab;

    private static WeaponRegisterer _instance;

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
        RegisterMovesets();
        RegisterWeapons();
    }

    private void RegisterMovesets()
    {
        // temp to test things before animations are shipped
        new SwordMoveset(_swordAnimator);
        new BowMoveset(null);
    }

    private void RegisterWeapons()
    {
        // temp to test things before animations are shipped
        new Weapon("Default Sword", WeaponNames.DefaultSword, Moveset.Movesets[MovesetNames.Sword], _defaultWeaponPrefab, 5f, typeof(Weapon));
        new Weapon("Default Bow", WeaponNames.DefaultBow, Moveset.Movesets[MovesetNames.Bow], null, 5f, typeof(Weapon));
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
    public static WeaponRegisterer Instance
    {
        get
        {
            return _instance;
        }
    }
}

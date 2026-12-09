using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This class contains the player's stats and a few methods related to the player 
/// far away from the character controller
/// </summary>
public class Player: MonoBehaviour, IBlessable
{
    // Field

    /// <summary>
    /// the object on which to attach the weapon
    /// </summary>
    [Header("External References")]
    [SerializeField] private GameObject _weaponHolder;

    /// <summary>
    /// a reference to the character controller
    /// </summary>
    [SerializeField] private MyCharacterController _characterController;

    /// <summary>
    /// The name of our character
    /// </summary>
    [Header("Player Stats")]
    [SerializeField] private string _characterName;

    /// <summary>
    /// Player's max hp
    /// </summary>
    [SerializeField] private float _maxHP;

    /// <summary>
    /// player's current hp
    /// </summary>
    [SerializeField] private float _hp;

    /// <summary>
    /// player's attack speed
    /// </summary>
    [SerializeField] private float _attackSpeed;

    /// <summary>
    /// player's movement speed
    /// </summary>
    [SerializeField] private float _movementSpeed;

    /// <summary>
    /// how much knockback does the player impart (move that to weapon?)
    /// </summary>
    [SerializeField] private float _knockbackPower;

    /// <summary>
    /// Is the player currently invincible
    /// </summary>
    [Header("Debug")]
    [SerializeField] private bool _invincible;

    /// <summary>
    /// The currently equipped weapon
    /// </summary>
    private Weapon _weapon;

    /// <summary>
    /// The instance of the currently equipped weapon
    /// </summary>
    private GameObject _weaponInstance;

    /// <summary>
    /// a backup of the max hp... this is to reestablish slider
    /// </summary>
    private float _defaultMaxHP;

    /// <summary>
    /// Face is implied by order in List
    /// Second list is all the Effects active on this face
    /// </summary>
    private List<List<BlessingEffect>> _blessingPerFace = new List<List<BlessingEffect>>();

    /// <summary>
    /// Face is implied by order in List
    /// Which weapon should be equipped based on dice face
    /// </summary>
    public List<Weapon> Loadout = new List<Weapon>();

    /// <summary>
    /// Delegate used for the OnHPChanged event
    /// </summary>
    /// <param name="newHP">the new value of the hp</param>
    public delegate void HPChanged(float newHP);

    /// <summary>
    /// Event called when HP is changed
    /// </summary>
    public static event HPChanged OnHPChanged;

    /// <summary>
    /// Delegate used for the OnMaxHPChanged
    /// </summary>
    /// <param name="newMaxHP">the new value of the max hp</param>
    public delegate void MaxHPChanged(float newMaxHP);

    /// <summary>
    /// The event called when the max hp is changed
    /// </summary>
    public static event MaxHPChanged OnMaxHPChanged;

    // Monobehavior

    /// <summary>
    /// if we have issues with the model, 
    /// uncomment for the weapon to use ShadowFollow() instead of being parented
    /// </summary>
    private void FixedUpdate()
    {
        //ShadowFollow();
    }

    // Functions
    
    /// <summary>
    /// Initialize default values
    /// </summary>
    public void Init()
    {
        _defaultMaxHP = _maxHP;
        AssingInitialLoadout();
        _blessingPerFace = GetEmptyBlessingList();
        Weapon = Loadout[GameManager.Instance.WhiteDice];
    }

    /// <summary>
    /// Instead of parenting the weapon to the weapon bone, follow it faithfully
    /// This is a debug method and hopefully will be commented when the model will be fixed
    /// </summary>
    public void ShadowFollow()
    {
        if (_weaponInstance != null)
        {
            _weaponInstance.transform.position = _weaponHolder.transform.position;
            _weaponInstance.transform.rotation = _weaponHolder.transform.rotation;
        }
    }

    /// <summary>
    /// Assings the initial weapon loadout. 
    /// Should be called by Init and that's kind of it. 
    /// </summary>
    private void AssingInitialLoadout()
    {
        Loadout = new List<Weapon>() {
            Weapon.Weapons[WeaponNames.DefaultSword],
            Weapon.Weapons[WeaponNames.DefaultSword],
            Weapon.Weapons[WeaponNames.DefaultSword],
            Weapon.Weapons[WeaponNames.DefaultSword],
            Weapon.Weapons[WeaponNames.DefaultSword],
            Weapon.Weapons[WeaponNames.DefaultSword]
            //Weapon.Weapons[WeaponNames.DefaultBow],
            //Weapon.Weapons[WeaponNames.DefaultBow],
            //Weapon.Weapons[WeaponNames.DefaultBow]
        };
    }

    /// <summary>
    /// When the player die, clear static fields so you can retry and pop the game over
    /// </summary>
    private void Die()
    {
        // animation

        GameManager.Instance.ClearStaticFields();

        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }

    /// <summary>
    /// Gives a list of BlessingEffects per face following the format of the similarly named variable
    /// </summary>
    /// <returns>A list containing 6 empty BlessingEffect lists</returns>
    public static List<List<BlessingEffect>> GetEmptyBlessingList()
    {
        return new List<List<BlessingEffect>>() { 
            new List<BlessingEffect>(),
            new List<BlessingEffect>(),
            new List<BlessingEffect>(),
            new List<BlessingEffect>(),
            new List<BlessingEffect>(),
            new List<BlessingEffect>()
        };
    }

    /// <summary>
    /// Get knocked back when hit
    /// </summary>
    /// <param name="attacker">who hurt you</param>
    /// <param name="knockblackStrength">how far do they push</param>
    public void ApplyIncomingKnockback(GameObject attacker, float knockblackStrength)
    {
        if (gameObject.TryGetComponent<Rigidbody>(out Rigidbody recieverRB))
        {
            Vector3 knockbackDirection = (gameObject.transform.position - attacker.transform.position).normalized;

            recieverRB.AddForce(knockbackDirection * knockblackStrength, ForceMode.Impulse);
        }
    }

    // Getter and Setter

    /// <summary>
    /// The player's name
    /// </summary>
    public string CharacterName
    {
        get
        {
            return _characterName;
        }
    }

    /// <summary>
    /// The player's max hp
    /// </summary>
    public float MaxHP
    {
        get
        {
            return _maxHP;
        }
        set
        {
            _maxHP = value;
            OnMaxHPChanged?.Invoke(_maxHP);
        }
    }

    /// <summary>
    /// The player's hp
    /// set keeps it between 0f and MaxHP. Die() is called when hp reach 0f. 
    /// </summary>
    public float HP
    {
        get
        {
            return _hp;
        }
        set
        {
            if (_invincible) return;

            if (value <= 0f)
            {
                _hp = 0f;
                Die();
            }
            else if (value > MaxHP)
            {
                _hp = MaxHP;
            }
            else
            {
                _hp = value;
            }

            OnHPChanged?.Invoke(_hp);
        }
    }

    /// <summary>
    /// The player's attack speed
    /// 1 == 100%
    /// </summary>
    public virtual float AttackSpeed
    {
        get
        {
            return _attackSpeed;
        }
        set
        {
            _attackSpeed = value;
        }
    }

    /// <summary>
    /// The player's movement speed
    /// Set is a bit more complicated as in the character controller, 
    /// movement speed is handled by many variables. 
    /// </summary>
    public virtual float MovementSpeed
    {
        get
        {
            return _movementSpeed;
        }
        set
        {
            _characterController.MaxGroundSpeed /= _movementSpeed;
            _characterController.MaxAirSpeed /= _movementSpeed;
            _characterController.MaxRunSpeed /= _movementSpeed;

            _movementSpeed = value;

            _characterController.MaxGroundSpeed *= _movementSpeed;
            _characterController.MaxAirSpeed *= _movementSpeed;
            _characterController.MaxRunSpeed *= _movementSpeed;
        }
    }

    /// <summary>
    /// The player's knockback (how far do you push)
    /// </summary>
    public virtual float Knockback
    {
        get
        {
            return _knockbackPower;
        }
        set
        {
            _knockbackPower = value;
        }
    }

    /// <summary>
    /// The player's active weapon. 
    /// On set, also change its prefab
    /// </summary>
    public Weapon Weapon
    {
        get
        {
            return _weapon;
        }
        set
        {
            // we need an animation in there
            if (_weapon != null)
            {
                Destroy(_weapon.Prefab);
            }

            _weapon = value;

            _weaponInstance = Instantiate(_weapon.Prefab, _weaponHolder.transform);
            _weaponInstance.transform.Rotate(Vector3.right, 180f);
        }
    }

    /// <summary>
    /// This gives access to the weapon instance, but does not let it be replaced
    /// Replace the weapon to do so, not the instance directly
    /// </summary>
    public GameObject WeaponInstance
    {
        get
        {
            return _weaponInstance;
        }
    }

    /// <summary>
    /// The player's damage
    /// </summary>
    public float Damage
    {
        get
        {
            return Weapon.Damage;
        }
        set
        {
            Weapon.Damage = value;
        }
    }

    /// <summary>
    /// First list represents a dice face
    /// Inner list contains all BlessingEffects that trigger on this face
    /// </summary>
    public List<List<BlessingEffect>> BlessingEffects
    {
        get
        {
            return _blessingPerFace;
        }
    }

    /// <summary>
    /// The default value of the max hp
    /// </summary>
    public float DefaultMaxHP
    {
        get
        {
            return _defaultMaxHP;
        }
    }
}

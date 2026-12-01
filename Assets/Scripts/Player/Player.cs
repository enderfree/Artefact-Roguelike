using UnityEngine;
using System.Collections.Generic;

public class Player: MonoBehaviour, IBlessable
{
    // Field
    [Header("External References")]
    [SerializeField] private GameObject _weaponHolder;
    [SerializeField] private MyCharacterController _characterController;

    [Header("Player Stats")]
    [SerializeField] private string _characterName;
    [SerializeField] private float _maxHP;
    [SerializeField] private float _hp;
    [SerializeField] private float _attackSpeed;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private float _knockbackPower;

    private Weapon _weapon;
    private GameObject _weaponInstance;
    private float _defaultMaxHP;

    // Face is implied by order in List
    private List<List<BlessingEffect>> _blessingPerFace = new List<List<BlessingEffect>>();

    // Face is implied by order in List
    public List<Weapon> Loadout = new List<Weapon>();

    public delegate void HPChanged(float newHP);
    public static event HPChanged OnHPChanged;

    public delegate void MaxHPChanged(float newMaxHP);
    public static event MaxHPChanged OnMaxHPChanged;

    // Monobehavior
    private void FixedUpdate()
    {
        if (_weaponInstance != null)
        {
            _weaponInstance.transform.position = _weaponHolder.transform.position;
            _weaponInstance.transform.rotation = _weaponHolder.transform.rotation;
        }
    }

    // Functions
    public void Init()
    {
        _defaultMaxHP = _maxHP;
        AssingInitialLoadout();
        _blessingPerFace = GetEmptyBlessingList();
        Weapon = Loadout[GameManager.Instance.WhiteDice];
    }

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

    private void Die()
    {
        // animation

        GameManager.Instance.ClearStaticFields();

        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }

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

    public void ApplyIncomingKnockback(GameObject attacker, float knockblackStrength)
    {
        if (gameObject.TryGetComponent<Rigidbody>(out Rigidbody recieverRB))
        {
            Vector3 knockbackDirection = (gameObject.transform.position - attacker.transform.position).normalized;

            recieverRB.AddForce(knockbackDirection * knockblackStrength, ForceMode.Impulse);
        }
    }

    // Getter and Setter
    public string CharacterName
    {
        get
        {
            return _characterName;
        }
    }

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

    public float HP
    {
        get
        {
            return _hp;
        }
        set
        {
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

            _weaponInstance = Instantiate(_weapon.Prefab);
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

    public float DefaultMaxHP
    {
        get
        {
            return _defaultMaxHP;
        }
    }
}

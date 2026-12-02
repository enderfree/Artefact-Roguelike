using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This class contains all that every enemies have in common.
/// Obviously, this means it does not include behavior, but some useful functions are there, like how to die. 
/// </summary>
public class Enemy : MonoBehaviour, IBlessable
{
    // Fields

    /// <summary>
    /// A list of all blessing effects affecting the enemy based on the current die face (0-5)
    /// </summary>
    private static List<List<BlessingEffect>> _enemyBlessings = new List<List<BlessingEffect>>();

    /// <summary>
    /// The name of the enemy
    /// </summary>
    [SerializeField] private EnemyNames _name;

    /// <summary>
    /// the max hp of the enemy
    /// </summary>
    [SerializeField] private float _maxHP;

    /// <summary>
    /// the current hp of the enemy
    /// </summary>
    [SerializeField] private float _hp;

    /// <summary>
    /// the attack speed of the enemy
    /// </summary>
    [SerializeField] private float _attackSpeed;

    /// <summary>
    /// the movement speed of the enemy
    /// </summary>
    [SerializeField] private float _movementSpeed;

    /// <summary>
    /// the damage the enemy deals
    /// </summary>
    [SerializeField] private float _damage;

    /// <summary>
    /// the knockback the enemy imparts upon hitting something
    /// </summary>
    [SerializeField] private float _knockbackPower;
    
    /// <summary>
    /// how affected by knockback they are
    /// </summary>
    [SerializeField] private float _knockbackMultiplyer;

    /// <summary>
    /// the animator of the enemy
    /// </summary>
    [SerializeField] protected Animator _animator;

    /// <summary>
    /// the enemy's rigid body. 
    /// A rigid body is needed for weapon hitbox detection. 
    /// </summary>
    [SerializeField] protected Rigidbody _rb;

    /// <summary>
    /// The delegate used for the OnEnemyDeath event
    /// </summary>
    /// <param name="enemyObject">who died</param>
    public delegate void EnemyDeath(GameObject enemyObject);

    /// <summary>
    /// Event called when an enemy dies
    /// </summary>
    public static event EnemyDeath OnEnemyDeath;

    // Functions

    /// <summary>
    /// apply the knockback on this enemy opon getting hit
    /// </summary>
    /// <param name="attacker">who hits on this</param>
    /// <param name="knockblackStrength">how strong they hit</param>
    public virtual void ApplyIncomingKnockback(GameObject attacker, float knockblackStrength)
    {
        if (gameObject.TryGetComponent<Rigidbody>(out Rigidbody recieverRB))
        {
            Vector3 knockbackDirection = (gameObject.transform.position - attacker.transform.position).normalized;

            recieverRB.AddForce(knockbackDirection * knockblackStrength * KnockbackMultipliyer, ForceMode.Impulse);
        }
    }

    /// <summary>
    /// Makes the enemy die. Should be called by animation. 
    /// </summary>
    public virtual void Die()
    {
        OnEnemyDeath?.Invoke(gameObject);

        Destroy(gameObject);
    }

    // Getters and Setters

    /// <summary>
    /// the name of the enemy
    /// </summary>
    public virtual EnemyNames Name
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
    /// The max hp of tis enemy
    /// </summary>
    public virtual float MaxHP
    {
        get
        {
            return _maxHP;
        }
        set
        {
            _maxHP = value;
        }
    }

    /// <summary>
    /// the current hp of this enemy
    /// </summary>
    public virtual float HP
    {
        get
        {
            return _hp;
        }
        set
        {
            // caps _hp between 0f and MaxHP. 
            // if hp is getting lower, but stays higher than 0f, trigger Hurt animation
            // if hp drops to 0f, start the death animation

            if (value <= 0f)
            {
                _animator.SetTrigger("Death");
            }
            else if (value > MaxHP)
            {
                _hp = MaxHP;
            }
            else
            {
                if (value < _hp)
                {
                    _animator.SetTrigger("Hurt");
                }

                _hp = value;
            }
        }
    }

    /// <summary>
    /// The enemy's attack animation speed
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
    /// the enemy's movement speed
    /// </summary>
    public virtual float MovementSpeed
    {
        get
        {
            return _movementSpeed;
        }
        set
        {
            _movementSpeed = value;
        }
    }

    /// <summary>
    /// How hard can this enemy knockback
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
    /// How affected is this enemy by knockback
    /// </summary>
    public virtual float KnockbackMultipliyer
    {
        get
        {
            return _knockbackMultiplyer;
        }
        set
        {
            _knockbackMultiplyer = value;
        }
    }

    /// <summary>
    /// how much damage does this enemy deal
    /// </summary>
    public virtual float Damage
    {
        get
        {
            return _damage;
        }
        set
        {
            _damage = value;
        }
    }

    /// <summary>
    /// First list represents a dice face
    /// Inner list contains all BlessingEffects that trigger on this face
    /// 0-5
    /// </summary>
    public virtual List<List<BlessingEffect>> BlessingEffects
    {
        get
        {
            return _enemyBlessings;
        }
    }
}

using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour, IBlessable
{
    // Fields
    private static List<List<BlessingEffect>> _enemyBlessings = new List<List<BlessingEffect>>();

    [SerializeField] private EnemyNames _name;
    [SerializeField] private float _maxHP;
    [SerializeField] private float _hp;
    [SerializeField] private float _attackSpeed;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private float _damage;
    [SerializeField] private float _knockbackPower;
    // how affected by knockback they are
    [SerializeField] private float _knockbackMultiplyer;
    [SerializeField] protected Animator _animator;

    public delegate void EnemyDeath(GameObject enemyObject);
    public static event EnemyDeath OnEnemyDeath;

    // Functions
    public virtual void ApplyIncomingKnockback(GameObject attacker, float knockblackStrength)
    {
        if (gameObject.TryGetComponent<Rigidbody>(out Rigidbody recieverRB))
        {
            Vector3 knockbackDirection = (gameObject.transform.position - attacker.transform.position).normalized;

            recieverRB.AddForce(knockbackDirection * knockblackStrength * KnockbackMultipliyer, ForceMode.Impulse);
        }
    }

    public virtual void Die()
    {
        OnEnemyDeath?.Invoke(gameObject);

        Destroy(gameObject);
    }

    // Getters and Setters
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

    public virtual float HP
    {
        get
        {
            return _hp;
        }
        set
        {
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
            _movementSpeed = value;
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
    /// </summary>
    public virtual List<List<BlessingEffect>> BlessingEffects
    {
        get
        {
            return _enemyBlessings;
        }
    }
}

using UnityEngine;

/// <summary>
/// The two pip enemy. 
/// A small and static enemy who lasers its foes. 
/// </summary>
public class TwoPip : Enemy
{
    // Field

    /// <summary>
    /// Two pip's LineRenderer. 
    /// </summary>
    [SerializeField] private LineRenderer _lr;

    /// <summary>
    /// An offset to the laser's source. 
    /// </summary>
    [SerializeField] private Vector3 _laserHeightAdjustment;

    /// <summary>
    /// How far can the laser go. 
    /// </summary>
    [SerializeField] private float _laserMaxRange;

    /// <summary>
    /// At which rate should the laser grow. 
    /// </summary>
    [SerializeField] private float _laserGrowthRate;

    /// <summary>
    /// the player's transform. 
    /// </summary>
    private Transform _playerTransform;

    /// <summary>
    /// if two pip is currently idle. 
    /// </summary>
    private bool _idle = true;

    /// <summary>
    /// If two pip is currently firing its laser. 
    /// </summary>
    private bool _laserOn = false;

    /// <summary>
    /// The current size of two pip's laser. 
    /// </summary>
    private float _laserSize = 0f;

    // Monobehaviour

    /// <summary>
    /// Innit on Awake
    /// </summary>
    private void Awake()
    {
        Innit();
    }

    /// <summary>
    /// Execute enemy logic in FixedUpdate (it's physiscs heavy)
    /// </summary>
    private void FixedUpdate()
    {
        ExecuteLogic();
    }

    // Functions

    /// <summary>
    /// Innitialize default values.
    /// </summary>
    private void Innit()
    {
        _playerTransform = GameObject.FindAnyObjectByType<Player>().transform;
    }

    /// <summary>
    /// If _idle, look for target. 
    /// If not, turn to face the player
    ///     If the laser is on, shoot the darn laser. 
    /// Nb. LineRenderer does not "collide" so a Raycast is used for "hitbox"
    ///     A physics box cast could likely be used too, but I ran into issues with it and forgot, 
    ///     so I didn't debug it further. 
    /// </summary>
    private void ExecuteLogic()
    {
        Vector3 direction = _playerTransform.position - transform.position;

        if (_idle)
        {
            if (Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit, direction.magnitude))
            {
                _idle = false;

                _animator.speed = AttackSpeed;
                _animator.SetTrigger("Attack");
            }
        }
        else
        {
            // transform.LookAt(_playerTransform); // too eficient
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                MovementSpeed * Time.fixedDeltaTime
            );

            if (_laserOn)
            {
                LaserSize += _laserGrowthRate * Time.fixedDeltaTime;

                _lr.SetPosition(0, transform.position + _laserHeightAdjustment);
                _lr.SetPosition(1, GetEndOfTheLine() + _laserHeightAdjustment);

                // Physics.BoxCast(_lr.GetPosition(0), new Vector3(0.5f, 0.5f, 0.05f), direction.normalized, out RaycastHit hit, Quaternion.LookRotation(direction), LaserSize);
                Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, LaserSize);

                if (hit.collider != null && hit.collider.gameObject.TryGetComponent<IBlessable>(out IBlessable blessable))
                {
                    blessable.HP -= Damage * Time.fixedDeltaTime;
                    blessable.ApplyIncomingKnockback(gameObject, Knockback);
                }
            }
        }
    }

    /// <summary>
    /// Get the position where the laser should end.
    /// </summary>
    /// <returns>the position where the laser should end</returns>
    private Vector3 GetEndOfTheLine()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, LaserSize))
        {
            return hit.point;
        }
        else
        {
            return transform.forward * LaserSize;
        }
    }

    /// <summary>
    /// Called by Animation. 
    /// Say that we are currently firering the laser. 
    /// </summary>
    public void FireLaser()
    {
        _laserOn = true;
    }
    
    /// <summary>
    /// Called by Animation. 
    /// Reset the values that were modified by the laser. 
    /// </summary>
    public void StopLazer()
    {
        _laserOn = false;

        _lr.SetPosition(0, Vector3.zero);
        _lr.SetPosition(1, Vector3.zero);

        LaserSize = 0f;
    }

    /// <summary>
    /// Called by the animation. Go back to idle after you attacked.
    /// </summary>
    public void AttackStop()
    {
        _idle = true;
    }

    // Getters and Setters

    /// <summary>
    /// I wanted to make a dynamic laser growth, but lacked the time, 
    /// so this is not exactly finished and currently temporarily returns an hardcoded value. 
    /// </summary>
    private float LaserSize
    {
        get
        {
            return 100f; //_laserSize;
        }
        set
        {
            _laserSize = value;

            if (_laserSize > _laserMaxRange)
            {
                _laserSize = _laserMaxRange;
            }
        }
    }
}

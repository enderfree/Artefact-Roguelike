using UnityEngine;

/// <summary>
/// The one pip enemy. 
/// It is a small enemy that dashes at the the player. 
/// </summary>
public class OnePip : Enemy
{
    // Fields

    /// <summary>
    /// The player's transform. 
    /// </summary>
    private Transform _playerTransform;

    /// <summary>
    /// Is this enemy idle. 
    /// </summary>
    private bool _idle = true;

    // Monobehavior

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

    /// <summary>
    /// If Onepip hits the player, hurt the player. 
    /// </summary>
    /// <param name="collision">what One Pip collided with</param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Player>(out Player playerStats))
        {
            playerStats.HP -= Damage;
            // no need to apply knockback on the player since the physics material takes care
            // of imparting velocity and it is very funny
        }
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
    /// If enemy is idle, look for target. 
    /// If there is a direct path between them and their target, attack the target. 
    /// </summary>
    private void ExecuteLogic()
    {
        if (_idle)
        {
            LookForTarget(out bool directPathFound, out Vector3 direction);

            if (directPathFound)
            {
                Attack(direction);
            }
        }
    }

    /// <summary>
    /// Look to see where the player is and if one pip can get to them in a direct line. 
    /// </summary>
    /// <param name="directPathFound">If one pip can reach the player in a direct line or not.</param>
    /// <param name="direction">The direction in which one pip needs to go to meet the player</param>
    private void LookForTarget(out bool directPathFound, out Vector3 direction)
    {
        direction = _playerTransform.position - transform.position;

        directPathFound = Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit, direction.magnitude);
    }

    /// <summary>
    /// Start the attack animation. 
    /// Enable gravity. (for maximum bounciness)
    /// Dash in the provided direction. 
    /// </summary>
    /// <param name="direction">in which way to dash</param>
    private void Attack(Vector3 direction)
    {
        _idle = false;

        _animator.speed = AttackSpeed;
        _animator.SetTrigger("Attack");

        _rb.useGravity = true;
        _rb.AddForce(direction * MovementSpeed, ForceMode.Impulse);
    }

    /// <summary>
    /// Stop in place when the attack animation is over. 
    /// Called by the animation. 
    /// </summary>
    public void AttackStop()
    {
        _rb.useGravity = false;
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        _idle = true;
    }
}

using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Weapon hitbox... how I will do it for the bow is not yet clear
/// </summary>
public class MeleeHurtBox : MonoBehaviour
{
    // Fields

    /// <summary>
    /// How much do we shake the camera when we hit something
    /// </summary>
    [SerializeField] float _onHitCameraShakeStrength;

    /// <summary>
    /// how much more impactful is the heavy attack compared to the light attack
    /// </summary>
    [SerializeField] float _heavyAttackMtpl;

    /// <summary>
    /// a reference to the player
    /// </summary>
    private Player _player;

    /// <summary>
    /// the camera to shake
    /// </summary>
    private CinemachineImpulseSource _mainCameraImpulseSource;

    // Monobehavior

    /// <summary>
    /// Init on Awake
    /// </summary>
    private void Awake()
    {
        Init();
    }

    /// <summary>
    /// If this hit an enemy, shake the camera a bit and freeze the enemy and player a bit
    /// </summary>
    /// <param name="other">the thing with which this hitbox collided's collider</param>
    private void OnTriggerEnter(Collider other)
    {
        // Debug.Log(other.gameObject.name);

        if (other.gameObject.TryGetComponent<Enemy>(out Enemy enemy))
        {
            _mainCameraImpulseSource.GenerateImpulse(_onHitCameraShakeStrength);
            StartCoroutine(FreezeTemporarily(enemy));
        }
    }

    // my functions

    /// <summary>
    /// Initialize default values
    /// </summary>
    private void Init()
    {
        _player = GameObject.FindAnyObjectByType<Player>();

        // the on hit impulse is directly linked to the cinemachine because
        // I don't want to have to add it to all weapons, but if we want a different shake depending on the weapon, 
        // we should totally make it a field in the weapon
        // note that I still made the force variable
        _mainCameraImpulseSource = GameObject.FindAnyObjectByType<CinemachineCamera>().gameObject.GetComponent<CinemachineImpulseSource>();
    }

    /// <summary>
    /// Freezes the player and enemies a bit before restarting them and applying the damage to the enemy 
    /// Damage is applied then so the enemy does not die before being frozen. 
    /// </summary>
    /// <param name="enemy">the enemy hit</param>
    /// <returns>wasted time</returns>
    private IEnumerator FreezeTemporarily(Enemy enemy)
    {
        MyCharacterController characterController = _player.GetComponent<MyCharacterController>();
        Animator playerAnimator = _player.GetComponentInChildren<Animator>();
        float playerAnimatorSpeed = playerAnimator.speed;

        bool enemyHasAnimator = enemy.gameObject.TryGetComponent<Animator>(out Animator enemyAnimator);
        float enemyAnimatorSpeed = 0f;

        playerAnimator.speed = 0f;
        characterController.AllowInput = false;

        if (enemyHasAnimator)
        {
            enemyAnimatorSpeed = enemyAnimator.speed;
            enemyAnimator.speed = 0f;
        }

        // How long do we freeze
        // (not a yet variable because only used here and we need to discuss how variable we make it)
        yield return new WaitForSeconds(0.05f);

        playerAnimator.speed = playerAnimatorSpeed;
        characterController.AllowInput = true;

        if (enemyHasAnimator)
        {
            enemyAnimator.speed = enemyAnimatorSpeed;
        }

        ApplyDamageAndKnockback(enemy);
    }

    /// <summary>
    /// applies damage and knockback based on attack type
    /// </summary>
    /// <param name="enemy">enemy to damage and knockback</param>
    private void ApplyDamageAndKnockback(Enemy enemy)
    {
        float damage = _player.Damage;
        float knockback = _player.Knockback;

        // made a switch case in case we want more things that deal extra damage later
        switch (_player.Weapon.Moveset.OnGoingAttack)
        {
            case AttackTypes.Heavy: 
                damage *= _heavyAttackMtpl;
                knockback *= _heavyAttackMtpl;
                break;
            default: 
                break;
        }

        enemy.HP -= damage;
        enemy.ApplyIncomingKnockback(_player.gameObject, knockback);
    }
}

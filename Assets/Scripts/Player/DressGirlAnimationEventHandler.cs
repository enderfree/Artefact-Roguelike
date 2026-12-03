using UnityEngine;

/// <summary>
/// Handles the player's animation events
/// </summary>
public class DressGirlAnimationEventHandler : MonoBehaviour
{
    // Fields

    /// <summary>
    /// A reference to the player
    /// </summary>
    [SerializeField] private Player _player;

    /// <summary>
    /// a reference to the character controller
    /// </summary>
    [SerializeField] private MyCharacterController _characterController;

    // Functions

    /// <summary>
    /// Activate the weapon hitbox when the player swings the weapon
    /// </summary>
    public void ActivateWeaponHitbox()
    {
        _player.WeaponInstance.transform.Find("Hitbox").gameObject.SetActive(true);
    }

    /// <summary>
    /// When the attacks ends, 
    /// Deactivate the weapon hitbox
    /// Tell the Weapon's Moveset that no attacks are currently being performed
    /// Allow the player to perform inputs once more. 
    /// </summary>
    public void DectivateWeaponHitbox()
    {
        _player.WeaponInstance.transform.Find("Hitbox").gameObject.SetActive(false);
        _player.Weapon.Moveset.OnGoingAttack = AttackTypes.None;
        _characterController.AllowInput = true;
    }
}

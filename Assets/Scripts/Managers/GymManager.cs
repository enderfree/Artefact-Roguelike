using UnityEngine;

/// <summary>
/// Lets you do what you want to try in the gym
/// </summary>
public class GymManager : MonoBehaviour
{
    /// <summary>
    /// A reference to the player
    /// </summary>
    [SerializeField] private Player _player;

    /// <summary>
    /// Init on start for Singleton
    /// </summary>
    private void Start()
    {
        Init();
    }

    /// <summary>
    /// Initialize values
    /// </summary>
    private void Init()
    {
        WeaponRegisterer.Instance.Init();
        _player.Weapon = Weapon.Weapons[WeaponNames.DefaultSword];
    }
}

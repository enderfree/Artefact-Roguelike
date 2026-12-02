using UnityEngine;

/// <summary>
/// Moveset for the sword
/// </summary>
public class SwordMoveset : Moveset
{
    /// <summary>
    /// Make a moveset from this class
    /// </summary>
    /// <param name="animator">the animator for the sword</param>
    public SwordMoveset(Animator animator) : base(MovesetNames.Sword, animator)
    {

    }

    // functions

    /// <summary>
    /// Perform a Light Attack with the sword
    /// </summary>
    public void LightAttack()
    {
        OnGoingAttack = AttackTypes.Light;
        MovesetAnimator.SetTrigger("LightAttack1");
    }

    /// <summary>
    /// Perform a Heavy Attack with the sword
    /// </summary>
    public void HeavyAttack()
    {
        OnGoingAttack = AttackTypes.Heavy;
        MovesetAnimator.SetTrigger("HeavyAttack");
    }
}

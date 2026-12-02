using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This Blessing/Curse effect can modify stats by a multiplyer
/// </summary>
public class StatMod : BlessingEffect
{
    // field

    /// <summary>
    /// Which stat is being targetted
    /// </summary>
    private PlayerStatNames _targetedStat;

    /// <summary>
    /// by how much is this stat being modified
    /// </summary>
    private float _multiplyer;

    // Constructor

    /// <summary>
    /// Assing default values and send it to BlessingEffect to make it registered there too
    /// </summary>
    /// <param name="targetedStat">which stat will be modified</param>
    /// <param name="multiplyer">by how much will this stat be modified</param>
    /// <param name="validFaces">which faces are valid for this blessing</param>
    /// <param name="mustBeOn">on how many faces must this effect be on</param>
    /// <param name="canBeOn">on how many faces can this effect be on</param>
    public StatMod(PlayerStatNames targetedStat, float multiplyer, List<int> validFaces, int mustBeOn, int canBeOn) : base(
        BlessingEffectNames.StatMod, 
        targetedStat.ToString() + (multiplyer < 1 ? "Down!": "Up!"),
        (multiplyer < 1 ? BlessingRarities.Curse : BlessingRarities.Boon), 
        validFaces, 
        mustBeOn, 
        canBeOn)
    {
        _targetedStat = targetedStat;
        _multiplyer = multiplyer;
    }

    // functions

    /// <summary>
    /// Multiply the appropriate stat by the multiplyer
    /// </summary>
    /// <param name="target">who recieve this effect</param>
    public override void ApplyEffect(IBlessable target)
    {
        switch (TargetedStat)
        {
            case PlayerStatNames.Health:
                target.HP *= Multiplyer;
                target.MaxHP *= Multiplyer;
                break;
            case PlayerStatNames.AttackSpeed:
                target.AttackSpeed *= Multiplyer;
                break;
            case PlayerStatNames.Speed:
                target.MovementSpeed *= Multiplyer;
                break;
            case PlayerStatNames.AttackDamage:
                target.Damage *= Multiplyer;
                break;
            case PlayerStatNames.Knockback:
                target.Knockback *= Multiplyer;
                break;
            default: 
                Debug.Log("StatMod/ApplyEffect: Blessing modifies an unhandled stat.");
                break;
        }
    }

    /// <summary>
    /// Divide the appropriate stat by the multiplyer
    /// </summary>
    /// <param name="target">who is freed from this effect</param>
    public override void RemoveEffect(IBlessable target)
    {
        switch (TargetedStat)
        {
            case PlayerStatNames.Health:
                target.MaxHP /= Multiplyer;
                target.HP /= Multiplyer;
                break;
            case PlayerStatNames.AttackSpeed:
                target.AttackSpeed /= Multiplyer;
                break;
            case PlayerStatNames.Speed:
                target.MovementSpeed /= Multiplyer;
                break;
            case PlayerStatNames.AttackDamage:
                target.Damage /= Multiplyer;
                break;
            case PlayerStatNames.Knockback:
                target.Knockback /= Multiplyer;
                break;
            default:
                Debug.Log("StatMod/RemoveEffect: Blessing modifies an unhandled stat.");
                break;
        }
    }

    // Getters and Setters

    /// <summary>
    /// Which stat will this modify
    /// </summary>
    public PlayerStatNames TargetedStat
    {
        get
        {
            return _targetedStat;
        }
    }

    /// <summary>
    /// by how much will the targetted stat be modified
    /// </summary>
    public float Multiplyer
    {
        get
        {
            return _multiplyer;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The concept of this game is that both Players and their foes can recieve BlessingEffects, 
/// and the whole dice thing although this one is less importat for IBlessable. 
/// 
/// Soo, IBlessable groups every fields and methods that are needed for BlessingEffects. 
/// For now, this is mainly stats. Hopefully, it will stay that way, but there is a chance this interface 
/// will need to be split later down the line. 
/// </summary>
public interface IBlessable
{
    /// <summary>
    /// First list represents a dice face
    /// Inner list contains all BlessingEffects that trigger on this face
    /// </summary>
    public List<List<BlessingEffect>> BlessingEffects { get; }

    /// <summary>
    /// Some blessing may impact your max hp
    /// </summary>
    public float MaxHP { get; set; }

    /// <summary>
    /// Some blessing may impact your hp
    /// </summary>
    public float HP { get; set; }

    /// <summary>
    /// Some blessing may impact your attack speed
    /// </summary>
    public float AttackSpeed { get; set; }

    /// <summary>
    /// Some blessing may impact your movement speed
    /// </summary>
    public float MovementSpeed { get; set; }

    /// <summary>
    /// Some blessing may impact your damage
    /// </summary>
    public float Damage { get; set; }

    /// <summary>
    /// Some blessing may impact your knockback
    /// </summary>
    public float Knockback { get; set; }

    /// <summary>
    /// Since IBlessable contains HP, Damage and Knockback, IBlessable became some kind of 
    /// WhatCanAttackAndTakeDamage class... This was just a test and may be beyond IBlessable's scope. 
    /// I will need to discuss it with the team, but this will likely be moved to a new interface, or 
    /// simply be removed and left to Player and Enemy to handle as they see fit. 
    /// </summary>
    /// <param name="attacker">Who dealt damage to this IBlessable</param>
    /// <param name="knockbackStrength">How strong is this attack's Knockback</param>
    public void ApplyIncomingKnockback(GameObject attacker, float knockbackStrength);

    /// <summary>
    /// ok, this is very funny but I need to cast as IBlessable to call it 
    /// so Enemy can't really override it, so I will comment this now
    /// </summary>
    /// <param name="reciever">the thing to push</param>
    /// <param name="attacker">the thing pushing</param>
    /// <param name="knockblackStrength">how strongly to push</param>
    //public virtual void ApplyIncomingKnockback(GameObject reciever, GameObject attacker, float knockblackStrength)
    //{
    //    if (reciever.TryGetComponent<Rigidbody>(out Rigidbody recieverRB))
    //    {
    //        Vector3 knockbackDirection = (reciever.transform.position - attacker.transform.position).normalized;

    //        recieverRB.AddForce(knockbackDirection * knockblackStrength, ForceMode.Impulse);
    //    }
    //}
}

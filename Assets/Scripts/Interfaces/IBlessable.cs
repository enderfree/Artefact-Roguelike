using System.Collections.Generic;
using UnityEngine;

public interface IBlessable
{
    /// <summary>
    /// First list represents a dice face
    /// Inner list contains all BlessingEffects that trigger on this face
    /// </summary>
    public List<List<BlessingEffect>> BlessingEffects { get; }
    public float MaxHP { get; set; }
    public float HP { get; set; }
    public float AttackSpeed { get; set; }
    public float MovementSpeed { get; set; }
    public float Damage { get; set; }
    public float Knockback { get; set; }

    public void ApplyIncomingKnockback(GameObject attacker, float knockbackStrength);

    /// <summary>
    /// ok, this is very funny but I need to cast as IBlessable to cast it 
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

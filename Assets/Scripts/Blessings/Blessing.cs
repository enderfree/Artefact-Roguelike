using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Blessing objects are the power ups in game that people choose between for their boosts
/// </summary>
public class Blessing: MonoBehaviour
{
    // Fields

    /// <summary>
    /// Public list of all existing blessings. Unsure if we will need it, but it's here just in case for now.
    /// </summary>
    public static List<Blessing> Blessings;

    /// <summary>
    /// Name of the blessing
    /// </summary>
    // Maybe replace that by a name generator?
    private BlessingNames _name;

    /// <summary>
    /// A positive BlessingEffect
    /// </summary>
    private BlessingEffect _effect;

    /// <summary>
    /// A negative BlessingEffect
    /// </summary>
    private BlessingEffect _curse;

    // Constructor
    /// <summary>
    /// Assing default values and place the blessing in the blessing list
    /// </summary>
    /// <param name="name">name of the blesing</param>
    /// <param name="effect">boon</param>
    /// <param name="curse">drawback</param>
    public Blessing(BlessingNames name, BlessingEffect effect, BlessingEffect curse)
    {
        _name = name;
        _effect = effect;
        _curse = curse;

        Blessings.Add(this);
    }

    // Getters and Setters
    /// <summary>
    /// The name of the blessing
    /// </summary>
    public virtual BlessingNames Name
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

    /// <summary>
    /// the positive effect of this blessing
    /// </summary>
    public virtual BlessingEffect Effect
    {
        get
        {
            return _effect;
        }
        set
        {
            _effect = value;
        }
    }

    /// <summary>
    /// the drawback that comes with this blessing
    /// </summary>
    public virtual BlessingEffect Curse
    {
        get
        {
            return _curse;
        }
        set
        {
            _curse = value;
        }
    }
}

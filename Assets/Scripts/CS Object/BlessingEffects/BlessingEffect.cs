using System;
using System.Collections.Generic;

/// <summary>
/// Effect provided by blessings. 
/// They must be applied to specfic dice sides and can affect any IBlessable
/// </summary>
public abstract class BlessingEffect
{
    // Fields

    /// <summary>
    /// A list of BlessingEffect for every blessing rarity. 
    /// Will allow us to to weigh rarity with this list sorted at creation, 
    /// avoiding any loop for performance. 
    /// </summary>
    public static Dictionary<BlessingRarities, List<BlessingEffect>> EffectPerRarity = new Dictionary<BlessingRarities, List<BlessingEffect>>();

    /// <summary>
    /// The name of this blessing effect
    /// </summary>
    private BlessingEffectNames _name;

    /// <summary>
    /// description of this blessing (used in menues and will be used in "tooltip")
    /// </summary>
    private string _description;

    /// <summary>
    /// The rarity helps for balancing
    /// </summary>
    private BlessingRarities _rarity;

    /// <summary>
    /// the die faces to which this effect can be added
    /// </summary>
    // 0-5, not 1-6 for list utilities
    private List<int> _validFaces = new List<int>();
    
    /// <summary>
    /// minimum number of die faces on which this can be put
    /// </summary>
    private int _mustBeOn; // will probably be reworked again

    /// <summary>
    /// maximum number of die faces on which this can be put
    /// </summary>
    private int _canBeOn; // will probably be reworked again

    // Constructors
    /// <summary>
    /// Assing default values and place the effect in the appropriate place based on its rarity
    /// </summary>
    /// <param name="name">the BlessingEffect's name</param>
    /// <param name="description">the BlessingEffect's description</param>
    /// <param name="rarity">the BlessingEffect's rarity</param>
    /// <param name="validFaces">which faces the BlessingEffect can go on (0-5)</param>
    /// <param name="mustBeOn">how many faces must this effect be applied to</param>
    /// <param name="canBeOn">how many faces can this effect be applied to</param>
    public BlessingEffect(BlessingEffectNames name, string description, BlessingRarities rarity, List<int> validFaces, int mustBeOn, int canBeOn)
    {
        _name = name;
        _description = description;
        _rarity = rarity;
        _validFaces = validFaces;
        _mustBeOn = mustBeOn;
        _canBeOn = canBeOn;

        EffectPerRarity[_rarity].Add(this);
    }

    // Functions
    /// <summary>
    /// How to apply this effect
    /// </summary>
    /// <param name="target">on whom to apply this effect</param>
    public abstract void ApplyEffect(IBlessable target);

    /// <summary>
    /// How to remove this effect
    /// </summary>
    /// <param name="target">who whom is no longer worthy.</param>
    public abstract void RemoveEffect(IBlessable target);

    /// <summary>
    /// Assing default values to the things that need some
    /// </summary>
    public static void Init()
    {
        foreach (BlessingRarities blessingRarities in Enum.GetValues(typeof(BlessingRarities)))
        {
            EffectPerRarity.Add(blessingRarities, new List<BlessingEffect>());
        }

        RegisterBlessingEffects();
    }

    /// <summary>
    /// Register all blessings in the system
    /// </summary>
    private static void RegisterBlessingEffects()
    {
        List<int> allFaces = new List<int>() { 0, 1, 2, 3, 4, 5 };

        new StatMod(PlayerStatNames.AttackSpeed, 1.1f, allFaces, 0, 1);
        new StatMod(PlayerStatNames.Speed, 1.1f, allFaces, 0, 1);
        new StatMod(PlayerStatNames.AttackDamage, 1.1f, allFaces, 0, 1);
        new StatMod(PlayerStatNames.Knockback, 1.1f, allFaces, 0, 1);

        new StatMod(PlayerStatNames.AttackSpeed, 0.9f, allFaces, 0, 1);
        new StatMod(PlayerStatNames.Speed, 0.9f, allFaces, 0, 1);
        new StatMod(PlayerStatNames.AttackDamage, 0.9f, allFaces, 0, 1);
        new StatMod(PlayerStatNames.Knockback, 0.9f, allFaces, 0, 1);
    }

    // getters and Setters

    /// <summary>
    /// The name of this effect
    /// </summary>
    public virtual BlessingEffectNames Name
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
    /// The description of this effect
    /// </summary>
    public virtual string Description
    {
        get
        {
            return _description;
        }
        set
        {
            _description = value;
        }
    }

    /// <summary>
    /// The rarity of this blessing. Used for balance.
    /// </summary>
    public virtual BlessingRarities Rarity
    {
        get
        {
            return _rarity;
        }
        set
        {
            _rarity = value;
        }
    }

    /// <summary>
    /// Which faces can this blessing go on
    /// </summary>
    public virtual List<int> ValidFaces
    {
        get
        {
            return _validFaces;
        }
    }

    /// <summary>
    /// minimum number of faces
    /// </summary>
    public virtual int MustBeOn
    {
        get
        {
            return _mustBeOn;
        }
        set
        {
            _mustBeOn = value;
        }
    }

    /// <summary>
    /// maximum number of faces
    /// </summary>
    public virtual int CanBeOn
    {
        get
        {
            return _canBeOn;
        }
        set
        {
            _canBeOn = value;
        }
    }
}

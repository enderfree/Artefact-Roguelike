using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// Weapons. What we weild to kill stuff
/// </summary>
public class Weapon
{
    // Fields

    /// <summary>
    /// I store all waepons in there upon registration for easy access later in the code
    /// </summary>
    public static Dictionary<WeaponNames, Weapon> Weapons = new Dictionary<WeaponNames, Weapon>();

    /// <summary>
    /// the displayed name of the weapon
    /// </summary>
    // I want to be able to add things to the name of the weapon mid game 
    [SerializeField] private string _name;

    /// <summary>
    /// the name of the weapon
    /// </summary>
    [SerializeField] private WeaponNames _weaponID;

    /// <summary>
    /// the moveset associated with the weapon (mostly animation binding)
    /// </summary>
    [SerializeField] private Moveset _moveset;

    /// <summary>
    /// the weapon prefab (its in game object)
    /// </summary>
    [SerializeField] private GameObject _prefab;

    /// <summary>
    /// How much damage does this weapon deal
    /// </summary>
    [SerializeField] private float _damage;
    // add a field for bows, I'm just not sure if range, velocity or path will be needed yet

    /// <summary>
    /// list of comboes. 
    /// string here should likely be changed to List<InputEnum>, 
    /// but we currently have no comboes, so I did not bother changing it yet. 
    /// </summary>
    public Dictionary<string, Action> Combos = new Dictionary<string, Action>();

    // Constructors

    /// <summary>
    /// Assing default values. 
    /// Fill combos. 
    /// Add weapon to the Weapons Dictionary
    /// </summary>
    /// <param name="name">the weapon's displayed name</param>
    /// <param name="weaponID">the weapon's identifyer in code</param>
    /// <param name="moveset">the weapon's moveset</param>
    /// <param name="prefab">the weapon's prefab</param>
    /// <param name="damage">how much damage does this weapon deal</param>
    public Weapon(string name, WeaponNames weaponID, Moveset moveset, GameObject prefab, float damage)
    {
        _name = name;
        _weaponID = weaponID;
        _moveset = moveset;
        _prefab = prefab;
        _damage = damage;

        FillCombos();
        Weapons.Add(_weaponID, this);
    }

    // Functions
    /// <summary>
    /// if you want to add weapon-specific combo, override this, call base and then add them in Combos
    /// </summary>
    protected virtual void FillCombos()
    {
        Combos = Moveset.Combos;
    }

    // Getters and Setters

    /// <summary>
    /// The weapon's displayed name
    /// </summary>
    public virtual string Name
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
    /// the weapon's in code id
    /// </summary>
    public virtual WeaponNames WeaponID
    {
        get
        {
            return _weaponID;
        }
        set
        {
            _weaponID = value;
        }
    }

    /// <summary>
    /// the weapon's moveset
    /// </summary>
    public virtual Moveset Moveset
    {
        get
        {
            return _moveset;
        }
        set
        {
            _moveset = value;
        }
    }

    /// <summary>
    /// the weapon's prefab
    /// </summary>
    public virtual GameObject Prefab
    {
        get
        {
            return _prefab;
        }
        // if we set a prefab, there's gonna be quite a few lines that I am not ready to do rn
    }

    /// <summary>
    /// the damage this weapon deals
    /// </summary>
    public virtual float Damage
    {
        get
        {
            return _damage;
        }
        set
        {
            _damage = value;
        }
    }
}

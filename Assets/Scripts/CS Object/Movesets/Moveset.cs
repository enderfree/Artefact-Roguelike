using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// A Moveset is mostly a mapping between an input and an animation
/// </summary>
public class Moveset
{
    // Fields

    /// <summary>
    /// Movesets are stored in this dictionary so I can refer to them from outside 
    /// (mostly when registering a weapon)
    /// </summary>
    public static Dictionary<MovesetNames, Moveset> Movesets = new Dictionary<MovesetNames, Moveset>();

    /// <summary>
    /// The name of the moveset
    /// </summary>
    private MovesetNames _name;

    /// <summary>
    /// The animator of the moveset.
    /// This is player animations. 
    /// The weapon is not actually part of it, it is simply attached to the player. 
    /// </summary>
    private Animator _animator;

    // not in constructor

    /// <summary>
    /// Which type of attack is currently being played by the animator. 
    /// Used so heavy can have different damage and knockback than light attacks. 
    /// </summary>
    private AttackTypes _onGoingAttack;

    /// <summary>
    /// list of comboes. 
    /// string here should likely be changed to List<InputEnum>, 
    /// but we currently have no comboes, so I did not bother changing it yet. 
    /// </summary>
    public Dictionary<string, Action> Combos = new Dictionary<string, Action>();

    /// <summary>
    /// List of comboes matching _pendingCombo 
    /// (will need to be changed from string to List<InputEnum> too)
    /// </summary>
    public List<string> PotentiallyMatchingCombos;

    /// <summary>
    /// the potential combo based on latest inputs
    /// </summary>
    protected string _pendingCombo = "";

    // Constructors

    /// <summary>
    /// Assign default values. 
    /// Always assign _onGoingAttack to None as there is no attack on going by default. 
    /// Then add the moveset to the Movesets dictionary
    /// </summary>
    /// <param name="name">the name of the moveset</param>
    /// <param name="animator">the animator of the moveset</param>
    public Moveset(MovesetNames name, Animator animator)
    {
        _name = name;
        _animator = animator;
        _onGoingAttack = AttackTypes.None;

        Movesets.Add(name, this);
    }

    // Functions

    /// <summary>
    /// compares _pendingCombo with the registered Combos to see which one is valid. 
    /// if there is no match, keep looking, otherwise, perform the combo
    /// </summary>
    /// <param name="actionUnicode">the value assigned to the action that was just performed</param>
    public virtual void HandleComboes(char actionUnicode)
    {
        if (_pendingCombo == "")
        {
            PotentiallyMatchingCombos = new List<string>(Combos.Keys);
        }

        _pendingCombo += actionUnicode;

        List<string> potentiallyMatchingComboes = PotentiallyMatchingCombos;
        int i = _pendingCombo.Length - 1;

        foreach (string combo in potentiallyMatchingComboes)
        {
            if (combo.Length >= _pendingCombo.Length && 
                combo[i] == _pendingCombo[i])
            {
                if (combo.Length == _pendingCombo.Length)
                {
                    Combos[_pendingCombo]();
                    _pendingCombo = "";
                }
            } 
            else 
            {
                PotentiallyMatchingCombos.Remove(combo);
            }
        }
    }

    // Getters and Setters

    /// <summary>
    /// The name of the moveset
    /// </summary>
    public virtual MovesetNames Name
    {
        get
        {
            return _name;
        }
    }

    /// <summary>
    /// the animator of the moveset
    /// </summary>
    public virtual Animator MovesetAnimator
    {
        get
        {
            return _animator;
        }
        set
        {
            _animator = value;
        }
    }

    /// <summary>
    /// Which attack is currently ongoing
    /// </summary>
    public virtual AttackTypes OnGoingAttack
    {
        get
        {
            return _onGoingAttack;
        }
        set
        {
            _onGoingAttack = value;
        }
    }
}

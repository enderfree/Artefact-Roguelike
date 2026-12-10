using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using KinematicCharacterController;
using System;

/// <summary>
/// Player input logic and movement options
/// </summary>
[RequireComponent(typeof(KinematicCharacterMotor))]
public class MyCharacterController : MonoBehaviour, ICharacterController
{
    /// <summary>
    /// Move action input reference
    /// </summary>
    public InputActionReference MoveAction;

    /// <summary>
    /// Jump action input reference
    /// </summary>
    public InputActionReference JumpAction;

    /// <summary>
    /// Sprint action input reference
    /// </summary>
    public InputActionReference SprintAction;

    /// <summary>
    /// Light attack action input reference
    /// </summary>
    public InputActionReference AttackAction;

    /// <summary>
    /// Heavy attack action input reference
    /// </summary>
    public InputActionReference HeavyAttackAction;

    /// <summary>
    /// The player's cinemachine
    /// </summary>
    public CinemachineOrbitalFollow PlayerCamera;

    /// <summary>
    /// The player's animator
    /// </summary>
    public Animator PlayerAnimator;

    /// <summary>
    /// A reference to the player's stat class
    /// </summary>
    public Player PlayerStats;

    /// <summary>
    /// Max speed when walking
    /// </summary>
    public float MaxGroundSpeed = 10f;

    /// <summary>
    /// Max speed when in the air
    /// </summary>
    public float MaxAirSpeed = 5f;

    /// <summary>
    /// Max speed when running
    /// </summary>
    public float MaxRunSpeed = 15f;

    /// <summary>
    /// the rate at which the player accelerates while walking
    /// </summary>
    public float GroundAcceleration = 5f;

    /// <summary>
    /// the rate at which the player accelerates while in the air
    /// </summary>
    public float AirAcceleration = 2f;

    /// <summary>
    /// the rate at which the player accelerates while running
    /// </summary>
    public float RunAcceleration = 9f;

    /// <summary>
    /// The strenght of the player's jump
    /// </summary>
    public float JumpStrength = 10f;

    /// <summary>
    /// prejump stuff so we are less pixel perfect so jumping is less frustrating
    /// </summary>
    public float JumpBuffer = 0f;

    /// <summary>
    /// postjump stuff so we are less pixel perfect so jumping is less frustrating
    /// </summary>
    public float CoyoteTime = 0f;

    /// <summary>
    /// the rate at which we can turn
    /// </summary>
    public float RotationRate = 5f;

    /// <summary>
    /// not 9.2N somehow
    /// </summary>
    public Vector3 Gravity = new Vector3(0, -10, 0);

    /// <summary>
    /// how long to wait after a Light Attack Input before blocking input
    /// </summary>
    public float LightAttackCommitLineancy;

    /// <summary>
    /// how long to wait after a Heavy Attack Input before blocking input
    /// </summary>
    public float HeavyAttackCommitLineancy;

    /// <summary>
    /// The move input translated from its Vector2 to a Vector3
    /// </summary>
    private Vector3 _moveInput;

    /// <summary>
    /// The look input translated from its Vector2 to a Vector3
    /// </summary>
    private Vector3 _lookInput;

    /// <summary>
    /// If the jump button is pressed (from float to bool)
    /// </summary>
    private bool _jumpPressed;

    /// <summary>
    /// If the sprint button is pressed (from float to bool)
    /// </summary>
    private bool _sprintPressed;

    /// <summary>
    /// If the light attack button is pressed (from float to bool)
    /// </summary>
    private bool _attackPressed;

    /// <summary>
    /// If the heavy attack button is pressed (from float to bool)
    /// </summary>
    private bool _heavyAttackPressed;

    /// <summary>
    /// If the player jumped this frame
    /// </summary>
    private bool _hasJumpedThisFrame;

    /// <summary>
    /// time since player jumped
    /// </summary>
    private float _timeSinceJumpRequested = Mathf.Infinity;

    /// <summary>
    /// time since the player was last grounded
    /// </summary>
    private float _timeSinceGrounded = Mathf.Infinity;

    /// <summary>
    /// A reference to the kinematic character motor
    /// </summary>
    private KinematicCharacterMotor _kinematicMotor;

    /// <summary>
    /// Are inputs currently allowed
    /// </summary>
    [NonSerialized] public bool AllowInput = true;

    // MonoBehavior

    /// <summary>
    /// Init on start
    /// </summary>
    private void Start()
    {
        Initialize();
    }

    // ICharacterController

    /// <summary>
    /// Turn the character based on the camera position
    /// </summary>
    /// <param name="currentRotation">the current angle of the character</param>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
    {
        if (_lookInput == Vector3.zero) return;

        Vector3 targetLookDirection = Vector3.Slerp(_kinematicMotor.CharacterForward, _lookInput, deltaTime * RotationRate);

        currentRotation = Quaternion.LookRotation(targetLookDirection, _kinematicMotor.CharacterUp);
    }

    /// <summary>
    /// move the player
    /// </summary>
    /// <param name="currentVelocity">the player's current velocity</param>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
    {
        if (_kinematicMotor.GroundingStatus.IsStableOnGround)
        {
            GroundMovement(ref currentVelocity, deltaTime);
        }
        else
        {
            AirMovement(ref currentVelocity, deltaTime);
        }

        ApplyJumping(ref currentVelocity, deltaTime);
    }

    /// <summary>
    /// Update inpits before character update
    /// </summary>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    public void BeforeCharacterUpdate(float deltaTime)
    {
        UpdateInputs();
    }

    /// <summary>
    /// Process Jump Post Update... post update...
    /// </summary>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    public void AfterCharacterUpdate(float deltaTime)
    {
        ProcessJumpPostUpdate(deltaTime);
    }

    /// <summary>
    /// All colliders are valis colliders
    /// </summary>
    /// <param name="coll">the collider of what's colliding with us</param>
    /// <returns>true</returns>
    public bool IsColliderValidForCollisions(Collider coll)
    {
        return true;
    }

    // I don't use the rest of the functions from this interface,
    // so I wont comment them so they keep their default XML
    public void OnDiscreteCollisionDetected(Collider hitCollider)
    {
    }

    public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
    {
    }

    public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
    {
    }

    public void PostGroundingUpdate(float deltaTime)
    {
    }

    public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
    {
    }

    // Kaermak

    /// <summary>
    /// Initialize default values
    /// </summary>
    private void Initialize()
    {
        _kinematicMotor = GetComponent<KinematicCharacterMotor>();
        _kinematicMotor.CharacterController = this;
    }

    /// <summary>
    /// Update all of the variable we use for inputs
    /// </summary>
    private void UpdateInputs()
    {
        if (!AllowInput) return;

        Vector2 moveActionInput = MoveAction.action.ReadValue<Vector2>();

        _moveInput = new Vector3(moveActionInput.x, 0, moveActionInput.y);
        _moveInput = Vector3.ClampMagnitude(_moveInput, 1);

        _moveInput = Quaternion.Euler(0f, PlayerCamera.HorizontalAxis.Value, 0f) * _moveInput;

        _lookInput = _moveInput;

        _jumpPressed = (JumpAction.action.ReadValue<float>() > 0);

        SprintPressed = (SprintAction.action.ReadValue<float>() > 0);

        if (_jumpPressed)
        {
            _timeSinceJumpRequested = 0f;
        }

        AttackPressed = (AttackAction.action.ReadValue<float>() > 0);
        HeavyAttackPressed = (HeavyAttackAction.action.ReadValue<float>() > 0);
    }

    /// <summary>
    /// Handles ground movement
    /// </summary>
    /// <param name="currentVelocity">the player's current velocity</param>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    private void GroundMovement(ref Vector3 currentVelocity, float deltaTime)
    {
        float maxSpeed = MaxGroundSpeed;
        float acceleration = GroundAcceleration;

        if (_sprintPressed)
        {
            maxSpeed = MaxRunSpeed;
            acceleration = RunAcceleration;
        }

        Vector3 targetVelocity = _moveInput * maxSpeed;
        currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, deltaTime * acceleration);
    }

    /// <summary>
    /// Handles in air movement
    /// </summary>
    /// <param name="currentVelocity">the player's current velocity</param>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    private void AirMovement(ref Vector3 currentVelocity, float deltaTime)
    {
        if (_moveInput.sqrMagnitude > 0)
        {
            Vector3 targetVelocity = _moveInput * MaxAirSpeed;

            Vector3 velocityDiff = Vector3.ProjectOnPlane(targetVelocity - currentVelocity, Gravity);

            currentVelocity += velocityDiff * deltaTime * AirAcceleration;
        }

        //Gravity
        currentVelocity += Gravity * deltaTime;
    }

    /// <summary>
    /// Check if we're allowed to jump. If so, jump. 
    /// </summary>
    /// <param name="currentVelocity">the player's current velocity</param>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    private void ApplyJumping(ref Vector3 currentVelocity, float deltaTime)
    {
        _hasJumpedThisFrame = false;

        if (_jumpPressed &&
            _timeSinceJumpRequested <= JumpBuffer && 
            (_kinematicMotor.GroundingStatus.IsStableOnGround || _timeSinceGrounded <= CoyoteTime))
        {
            _kinematicMotor.ForceUnground();

            Vector3 jumpForce = _kinematicMotor.CharacterUp * JumpStrength;

            currentVelocity += jumpForce;

            _timeSinceJumpRequested = Mathf.Infinity;
            _timeSinceGrounded = Mathf.Infinity;

            _hasJumpedThisFrame = true;
        }

        _timeSinceJumpRequested += deltaTime;
    }

    /// <summary>
    /// Update a few variables relating to the grounded status
    /// </summary>
    /// <param name="deltaTime">how much time passed since the last loop call</param>
    protected void ProcessJumpPostUpdate(float deltaTime)
    {
        // If we're on a ground surface, we are allowed to jump, so set timeSinceLastAbleToJump to 0
        if (_kinematicMotor.GroundingStatus.IsStableOnGround)
        {
            // We make sure that we haven't jumped this frame though, as we might have triggered a jump but still touching ground. Reseting timeSinceLastAbleToJump in that case wouldn't be a good idea
            if (!_hasJumpedThisFrame)
            {
                _timeSinceGrounded = 0f;
            }
        }
        else
        {
            // Keep track of time since we were last able to jump (for grace period)
            _timeSinceGrounded += deltaTime;
        }
    }

    // My Functions!
    
    // Getters and Setters

    private bool SprintPressed
    {
        get
        {
            return _sprintPressed;
        }
        set
        {
            if (_sprintPressed != value)
            {
                _sprintPressed = value;
                PlayerAnimator.SetBool("Moving", _sprintPressed);
            }
        }
    }

    /// <summary>
    /// Return if the light attack is currently pressed. 
    /// On set, if the new value is true and the old was not, perform the attack. 
    /// </summary>
    private bool AttackPressed
    {
        get
        {
            return _attackPressed;
        }
        set
        {
            if (_attackPressed != value)
            {
                _attackPressed = value;

                if (_attackPressed)
                {
                    if (PlayerStats.Weapon.Moveset is SwordMoveset moveset)
                    {
                        // I'm doing this here instead of in the input listener so it's not constantly assigned
                        PlayerAnimator.speed = PlayerStats.AttackSpeed;
                        StartCoroutine(GameManager.Instance.DoAfterSeconds(() => { AllowInput = false; _moveInput = Vector3.zero; }, LightAttackCommitLineancy));
                        moveset.LightAttack();
                    }
                }
            }
        }
    }

    /// <summary>
    /// Return if the heavy attack is currently pressed. 
    /// On set, if the new value is true and the old was not, perform the attack. 
    /// </summary>
    private bool HeavyAttackPressed
    {
        get
        {
            return _heavyAttackPressed;
        }
        set
        {
            if (_heavyAttackPressed != value)
            {
                _heavyAttackPressed = value;
                return; // heavy currently missing on model
                if (_heavyAttackPressed)
                {
                    if (PlayerStats.Weapon.Moveset is SwordMoveset moveset)
                    {
                        // I'm doing this here instead of in the input listener so it's not constantly assigned
                        PlayerAnimator.speed = PlayerStats.AttackSpeed;
                        StartCoroutine(GameManager.Instance.DoAfterSeconds(() => { AllowInput = false; _moveInput = Vector3.zero; }, HeavyAttackCommitLineancy));
                        moveset.HeavyAttack();
                    }
                }
            }
        }
    }
}

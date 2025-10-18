/*
MESSAGE FROM CREATOR: This script was coded by Mena. You can use it in your games either these are commercial or
personal projects. You can even add or remove functions as you wish. However, you cannot sell copies of this
script by itself, since it is originally distributed as a free product.
I wish you the best for your project. Good luck!

P.S: If you need more cars, you can check my other vehicle assets on the Unity Asset Store, perhaps you could find
something useful for your game. Best regards, Mena.

REFACTORED: Split into multiple single-responsibility classes:
- PrometeoCarPhysics: Movement, steering, braking, drifting
- PrometeoCarEffects: Visual effects, sounds, UI
- PrometeoCarInput: Input handling (keyboard & touch)
- PrometeoCarController: Main orchestrator (this file)
*/

using UnityEngine;

[RequireComponent(typeof(PrometeoCarPhysics))]
[RequireComponent(typeof(PrometeoCarMovement))]
[RequireComponent(typeof(PrometeoCarEffects))]
[RequireComponent(typeof(PrometeoCarInput))]
public class PrometeoCarController : MonoBehaviour
{
  // WHEEL REFERENCES - Keep in main controller for Unity Inspector
  [Header("WHEELS")]
  public GameObject frontLeftMesh;
  public WheelCollider frontLeftCollider;
  public GameObject frontRightMesh;
  public WheelCollider frontRightCollider;
  public GameObject rearLeftMesh;
  public WheelCollider rearLeftCollider;
  public GameObject rearRightMesh;
  public WheelCollider rearRightCollider;

  [Header("EFFECTS")]
  public bool useEffects = false;
  public ParticleSystem RLWParticleSystem;
  public ParticleSystem RRWParticleSystem;
  public TrailRenderer RLWTireSkid;
  public TrailRenderer RRWTireSkid;

  [Header("UI")]
  public bool useUI = false;
  public UnityEngine.UI.Text carSpeedText;

  [Header("SOUNDS")]
  public bool useSounds = false;
  public AudioSource carEngineSound;
  public AudioSource tireScreechSound;

  [Header("CONTROLS")]
  public bool useTouchControls = false;
  public GameObject throttleButton;
  public GameObject reverseButton;
  public GameObject turnRightButton;
  public GameObject turnLeftButton;
  public GameObject handbrakeButton;

  private PrometeoCarPhysics carPhysics;
  private PrometeoCarEffects carEffects;
  private PrometeoCarInput carInput;

  // Public accessors for backward compatibility
  public float carSpeed => carPhysics != null ? carPhysics.carSpeed : 0f;
  public bool isDrifting => carPhysics != null ? carPhysics.isDrifting : false;
  public bool isTractionLocked => carPhysics != null ? carPhysics.isTractionLocked : false;

  // Property accessors for physics settings
  public int maxSpeed
  {
    get => carPhysics != null ? carPhysics.maxSpeed : 90;
    set { if (carPhysics != null) carPhysics.maxSpeed = value; }
  }
  public int maxReverseSpeed
  {
    get => carPhysics != null ? carPhysics.maxReverseSpeed : 45;
    set { if (carPhysics != null) carPhysics.maxReverseSpeed = value; }
  }
  public int accelerationMultiplier
  {
    get => carPhysics != null ? carPhysics.accelerationMultiplier : 2;
    set { if (carPhysics != null) carPhysics.accelerationMultiplier = value; }
  }
  public int maxSteeringAngle
  {
    get => carPhysics != null ? carPhysics.maxSteeringAngle : 27;
    set { if (carPhysics != null) carPhysics.maxSteeringAngle = value; }
  }
  public float steeringSpeed
  {
    get => carPhysics != null ? carPhysics.steeringSpeed : 0.5f;
    set { if (carPhysics != null) carPhysics.steeringSpeed = value; }
  }
  public int brakeForce
  {
    get => carPhysics != null ? carPhysics.brakeForce : 350;
    set { if (carPhysics != null) carPhysics.brakeForce = value; }
  }
  public int decelerationMultiplier
  {
    get => carPhysics != null ? carPhysics.decelerationMultiplier : 2;
    set { if (carPhysics != null) carPhysics.decelerationMultiplier = value; }
  }
  public int handbrakeDriftMultiplier
  {
    get => carPhysics != null ? carPhysics.handbrakeDriftMultiplier : 5;
    set { if (carPhysics != null) carPhysics.handbrakeDriftMultiplier = value; }
  }
  public float jumpForce
  {
    get => carPhysics != null ? carPhysics.jumpForce : 10f;
    set { if (carPhysics != null) carPhysics.jumpForce = value; }
  }
  public float jumpCooldown
  {
    get => carPhysics != null ? carPhysics.jumpCooldown : 0.5f;
    set { if (carPhysics != null) carPhysics.jumpCooldown = value; }
  }

  void Awake()
  {
    // Get references to component classes
    carPhysics = GetComponent<PrometeoCarPhysics>();
    carEffects = GetComponent<PrometeoCarEffects>();
    carInput = GetComponent<PrometeoCarInput>();

    if (carPhysics == null)
      Debug.LogError("PrometeoCarPhysics component is missing!");
    if (carEffects == null)
      Debug.LogError("PrometeoCarEffects component is missing!");
    if (carInput == null)
      Debug.LogError("PrometeoCarInput component is missing!");

    // Pass references to components
    InitializeComponents();
  }

  void InitializeComponents()
  {
    // Pass wheel colliders to physics
    if (carPhysics != null)
    {
      carPhysics.frontLeftCollider = frontLeftCollider;
      carPhysics.frontRightCollider = frontRightCollider;
      carPhysics.rearLeftCollider = rearLeftCollider;
      carPhysics.rearRightCollider = rearRightCollider;
    }

    // Pass visual references to effects
    if (carEffects != null)
    {
      carEffects.frontLeftMesh = frontLeftMesh;
      carEffects.frontRightMesh = frontRightMesh;
      carEffects.rearLeftMesh = rearLeftMesh;
      carEffects.rearRightMesh = rearRightMesh;
      carEffects.frontLeftCollider = frontLeftCollider;
      carEffects.frontRightCollider = frontRightCollider;
      carEffects.rearLeftCollider = rearLeftCollider;
      carEffects.rearRightCollider = rearRightCollider;
      carEffects.useEffects = useEffects;
      carEffects.RLWParticleSystem = RLWParticleSystem;
      carEffects.RRWParticleSystem = RRWParticleSystem;
      carEffects.RLWTireSkid = RLWTireSkid;
      carEffects.RRWTireSkid = RRWTireSkid;
      carEffects.useUI = useUI;
      carEffects.carSpeedText = carSpeedText;
      carEffects.useSounds = useSounds;
      carEffects.carEngineSound = carEngineSound;
      carEffects.tireScreechSound = tireScreechSound;
    }

    // Pass input references to input handler
    if (carInput != null)
    {
      carInput.useTouchControls = useTouchControls;
      carInput.throttleButton = throttleButton;
      carInput.reverseButton = reverseButton;
      carInput.turnRightButton = turnRightButton;
      carInput.turnLeftButton = turnLeftButton;
      carInput.handbrakeButton = handbrakeButton;
    }
  }

  // Public methods for external scripts (backward compatibility)
  public void Jump()
  {
    if (carPhysics != null)
      carPhysics.Jump();
  }

  public void GoForward()
  {
    if (carPhysics != null)
      carPhysics.GoForward();
  }

  public void GoReverse()
  {
    if (carPhysics != null)
      carPhysics.GoReverse();
  }

  public void TurnLeft()
  {
    if (carPhysics != null)
      carPhysics.TurnLeft();
  }

  public void TurnRight()
  {
    if (carPhysics != null)
      carPhysics.TurnRight();
  }

  public void Handbrake()
  {
    if (carPhysics != null)
      carPhysics.Handbrake();
  }

  public void RecoverTraction()
  {
    if (carPhysics != null)
      carPhysics.RecoverTraction();
  }

  public void ResetSteeringAngle()
  {
    if (carPhysics != null)
      carPhysics.ResetSteeringAngle();
  }

  // Collision detection for dangerous cubes
  void OnCollisionEnter(Collision collision)
  {
    // Check if the collided object is a dangerous cube (name contains "Cube")
    if (collision.gameObject.name.Contains("Cube"))
    {
      Debug.Log($"Car collided with dangerous cube: {collision.gameObject.name}. Resetting level...");
      
      // Reset the level using GameManager
      if (GameManager.Instance != null)
      {
        GameManager.Instance.RestartLevel();
      }
      else
      {
        // Fallback: reload the current scene directly
        UnityEngine.SceneManagement.SceneManager.LoadScene(
          UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
      }
    }
  }
}

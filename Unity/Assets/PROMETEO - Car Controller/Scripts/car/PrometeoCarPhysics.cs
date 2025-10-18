using UnityEngine;

public class PrometeoCarPhysics : MonoBehaviour
{
  [Header("WHEEL COLLIDERS")]
  [HideInInspector] public WheelCollider frontLeftCollider;
  [HideInInspector] public WheelCollider frontRightCollider;
  [HideInInspector] public WheelCollider rearLeftCollider;
  [HideInInspector] public WheelCollider rearRightCollider;

  [Header("CAR SETTINGS")]
  [Range(20, 190)]
  public int maxSpeed = 90;
  [Range(10, 120)]
  public int maxReverseSpeed = 45;
  [Range(1, 10)]
  public int accelerationMultiplier = 2;
  [Range(10, 45)]
  public int maxSteeringAngle = 27;
  [Range(0.1f, 1f)]
  public float steeringSpeed = 0.5f;
  [Range(100, 600)]
  public int brakeForce = 350;
  [Range(1, 10)]
  public int decelerationMultiplier = 2;
  [Range(1, 10)]
  public int handbrakeDriftMultiplier = 5;
  public Vector3 bodyMassCenter;

  [Header("JUMP SETTINGS")]
  [Range(5, 20)]
  public float jumpForce = 10f;
  [Range(0.1f, 2f)]
  public float jumpCooldown = 0.5f;

  // Public state
  [HideInInspector] public float carSpeed;
  [HideInInspector] public bool isDrifting;
  [HideInInspector] public bool isTractionLocked;
  [HideInInspector] public bool isGrounded = true;

  // Private state
  private Rigidbody carRigidbody;
  private PrometeoCarMovement carMovement;
  private float steeringAxis;
  private float driftingAxis;
  private float lastJumpTime = 0f;
  private bool deceleratingCar;

  // Wheel friction data
  private WheelFrictionCurve FLwheelFriction;
  private float FLWextremumSlip;
  private WheelFrictionCurve FRwheelFriction;
  private float FRWextremumSlip;
  private WheelFrictionCurve RLwheelFriction;
  private float RLWextremumSlip;
  private WheelFrictionCurve RRwheelFriction;
  private float RRWextremumSlip;

  void Start()
  {
    carRigidbody = GetComponent<Rigidbody>();
    carMovement = GetComponent<PrometeoCarMovement>();
    carRigidbody.centerOfMass = bodyMassCenter;
    InitializeWheelFriction();
  }

  void Update()
  {
    UpdateCarData();
    CheckGrounded();
  }

  private void InitializeWheelFriction()
  {
    FLwheelFriction = new WheelFrictionCurve();
    FLwheelFriction.extremumSlip = frontLeftCollider.sidewaysFriction.extremumSlip;
    FLWextremumSlip = frontLeftCollider.sidewaysFriction.extremumSlip;
    FLwheelFriction.extremumValue = frontLeftCollider.sidewaysFriction.extremumValue;
    FLwheelFriction.asymptoteSlip = frontLeftCollider.sidewaysFriction.asymptoteSlip;
    FLwheelFriction.asymptoteValue = frontLeftCollider.sidewaysFriction.asymptoteValue;
    FLwheelFriction.stiffness = frontLeftCollider.sidewaysFriction.stiffness;

    FRwheelFriction = new WheelFrictionCurve();
    FRwheelFriction.extremumSlip = frontRightCollider.sidewaysFriction.extremumSlip;
    FRWextremumSlip = frontRightCollider.sidewaysFriction.extremumSlip;
    FRwheelFriction.extremumValue = frontRightCollider.sidewaysFriction.extremumValue;
    FRwheelFriction.asymptoteSlip = frontRightCollider.sidewaysFriction.asymptoteSlip;
    FRwheelFriction.asymptoteValue = frontRightCollider.sidewaysFriction.asymptoteValue;
    FRwheelFriction.stiffness = frontRightCollider.sidewaysFriction.stiffness;

    RLwheelFriction = new WheelFrictionCurve();
    RLwheelFriction.extremumSlip = rearLeftCollider.sidewaysFriction.extremumSlip;
    RLWextremumSlip = rearLeftCollider.sidewaysFriction.extremumSlip;
    RLwheelFriction.extremumValue = rearLeftCollider.sidewaysFriction.extremumValue;
    RLwheelFriction.asymptoteSlip = rearLeftCollider.sidewaysFriction.asymptoteSlip;
    RLwheelFriction.asymptoteValue = rearLeftCollider.sidewaysFriction.asymptoteValue;
    RLwheelFriction.stiffness = rearLeftCollider.sidewaysFriction.stiffness;

    RRwheelFriction = new WheelFrictionCurve();
    RRwheelFriction.extremumSlip = rearRightCollider.sidewaysFriction.extremumSlip;
    RRWextremumSlip = rearRightCollider.sidewaysFriction.extremumSlip;
    RRwheelFriction.extremumValue = rearRightCollider.sidewaysFriction.extremumValue;
    RRwheelFriction.asymptoteSlip = rearRightCollider.sidewaysFriction.asymptoteSlip;
    RRwheelFriction.asymptoteValue = rearRightCollider.sidewaysFriction.asymptoteValue;
    RRwheelFriction.stiffness = rearRightCollider.sidewaysFriction.stiffness;
  }

  private void UpdateCarData()
  {
    carSpeed = (2 * Mathf.PI * frontLeftCollider.radius * frontLeftCollider.rpm * 60) / 1000;
  }

  private void CheckGrounded()
  {
    isGrounded = frontLeftCollider.isGrounded || frontRightCollider.isGrounded ||
                 rearLeftCollider.isGrounded || rearRightCollider.isGrounded;
  }

  // STEERING METHODS
  public void TurnLeft()
  {
    steeringAxis = steeringAxis - (Time.deltaTime * 10f * steeringSpeed);
    if (steeringAxis < -1f) steeringAxis = -1f;
    
    var steeringAngle = steeringAxis * maxSteeringAngle;
    frontLeftCollider.steerAngle = Mathf.Lerp(frontLeftCollider.steerAngle, steeringAngle, steeringSpeed);
    frontRightCollider.steerAngle = Mathf.Lerp(frontRightCollider.steerAngle, steeringAngle, steeringSpeed);
  }

  public void TurnRight()
  {
    steeringAxis = steeringAxis + (Time.deltaTime * 10f * steeringSpeed);
    if (steeringAxis > 1f) steeringAxis = 1f;
    
    var steeringAngle = steeringAxis * maxSteeringAngle;
    frontLeftCollider.steerAngle = Mathf.Lerp(frontLeftCollider.steerAngle, steeringAngle, steeringSpeed);
    frontRightCollider.steerAngle = Mathf.Lerp(frontRightCollider.steerAngle, steeringAngle, steeringSpeed);
  }

  public void ResetSteeringAngle()
  {
    if (steeringAxis < 0f)
      steeringAxis = steeringAxis + (Time.deltaTime * 10f * steeringSpeed);
    else if (steeringAxis > 0f)
      steeringAxis = steeringAxis - (Time.deltaTime * 10f * steeringSpeed);
    
    if (Mathf.Abs(frontLeftCollider.steerAngle) < 1f)
      steeringAxis = 0f;
    
    var steeringAngle = steeringAxis * maxSteeringAngle;
    frontLeftCollider.steerAngle = Mathf.Lerp(frontLeftCollider.steerAngle, steeringAngle, steeringSpeed);
    frontRightCollider.steerAngle = Mathf.Lerp(frontRightCollider.steerAngle, steeringAngle, steeringSpeed);
  }

  // MOVEMENT DELEGATION
  public void GoForward()
  {
    if (carMovement != null)
      carMovement.GoForward();
  }

  public void GoReverse()
  {
    if (carMovement != null)
      carMovement.GoReverse();
  }

  public void ThrottleOff()
  {
    if (carMovement != null)
      carMovement.ThrottleOff();
  }

  public void DecelerateCar()
  {
    if (carMovement != null)
      carMovement.DecelerateCar();
  }

  public void Brakes()
  {
    if (carMovement != null)
      carMovement.Brakes();
  }

  // DRIFTING AND TRACTION METHODS

  // DRIFTING AND TRACTION METHODS
  public void Handbrake()
  {
    CancelInvoke("RecoverTraction");
    driftingAxis = driftingAxis + Time.deltaTime;
    float secureStartingPoint = driftingAxis * FLWextremumSlip * handbrakeDriftMultiplier;

    if (secureStartingPoint < FLWextremumSlip)
      driftingAxis = FLWextremumSlip / (FLWextremumSlip * handbrakeDriftMultiplier);
    
    if (driftingAxis > 1f) driftingAxis = 1f;

    if (carMovement != null)
      isDrifting = Mathf.Abs(carMovement.GetLocalVelocityX()) > 2.5f;

    if (driftingAxis < 1f)
    {
      FLwheelFriction.extremumSlip = FLWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      frontLeftCollider.sidewaysFriction = FLwheelFriction;

      FRwheelFriction.extremumSlip = FRWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      frontRightCollider.sidewaysFriction = FRwheelFriction;

      RLwheelFriction.extremumSlip = RLWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      rearLeftCollider.sidewaysFriction = RLwheelFriction;

      RRwheelFriction.extremumSlip = RRWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      rearRightCollider.sidewaysFriction = RRwheelFriction;
    }

    isTractionLocked = true;
  }

  public void RecoverTraction()
  {
    isTractionLocked = false;
    driftingAxis = driftingAxis - (Time.deltaTime / 1.5f);
    if (driftingAxis < 0f) driftingAxis = 0f;

    if (FLwheelFriction.extremumSlip > FLWextremumSlip)
    {
      FLwheelFriction.extremumSlip = FLWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      frontLeftCollider.sidewaysFriction = FLwheelFriction;

      FRwheelFriction.extremumSlip = FRWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      frontRightCollider.sidewaysFriction = FRwheelFriction;

      RLwheelFriction.extremumSlip = RLWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      rearLeftCollider.sidewaysFriction = RLwheelFriction;

      RRwheelFriction.extremumSlip = RRWextremumSlip * handbrakeDriftMultiplier * driftingAxis;
      rearRightCollider.sidewaysFriction = RRwheelFriction;

      Invoke("RecoverTraction", Time.deltaTime);
    }
    else if (FLwheelFriction.extremumSlip < FLWextremumSlip)
    {
      FLwheelFriction.extremumSlip = FLWextremumSlip;
      frontLeftCollider.sidewaysFriction = FLwheelFriction;

      FRwheelFriction.extremumSlip = FRWextremumSlip;
      frontRightCollider.sidewaysFriction = FRwheelFriction;

      RLwheelFriction.extremumSlip = RLWextremumSlip;
      rearLeftCollider.sidewaysFriction = RLwheelFriction;

      RRwheelFriction.extremumSlip = RRWextremumSlip;
      rearRightCollider.sidewaysFriction = RRwheelFriction;

      driftingAxis = 0f;
    }
  }

  public void Jump()
  {
    if (Time.time - lastJumpTime >= jumpCooldown && isGrounded)
    {
      carRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
      lastJumpTime = Time.time;
      isGrounded = false;
    }
  }

  public bool IsDecelerating() => deceleratingCar;
  public void SetDecelerating(bool value) => deceleratingCar = value;
  public float GetLocalVelocityX() 
  {
    if (carMovement != null)
      return carMovement.GetLocalVelocityX();
    return 0f;
  }
  public float GetSteeringAxis() => steeringAxis;
}


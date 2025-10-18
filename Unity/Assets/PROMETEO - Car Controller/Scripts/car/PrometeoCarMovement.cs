using UnityEngine;

public class PrometeoCarMovement : MonoBehaviour
{
  private PrometeoCarPhysics carPhysics;
  private Rigidbody carRigidbody;
  
  private float throttleAxis;
  private float localVelocityZ;
  private float localVelocityX;

  void Awake()
  {
    carPhysics = GetComponent<PrometeoCarPhysics>();
    carRigidbody = GetComponent<Rigidbody>();
  }

  void Update()
  {
    localVelocityX = transform.InverseTransformDirection(carRigidbody.linearVelocity).x;
    localVelocityZ = transform.InverseTransformDirection(carRigidbody.linearVelocity).z;
  }

  // ENGINE AND BRAKING METHODS
  public void GoForward()
  {
    carPhysics.isDrifting = Mathf.Abs(localVelocityX) > 2.5f;
    
    throttleAxis = throttleAxis + (Time.deltaTime * 3f);
    if (throttleAxis > 1f) throttleAxis = 1f;

    if (localVelocityZ < -1f)
    {
      Brakes();
    }
    else
    {
      if (Mathf.RoundToInt(carPhysics.carSpeed) < carPhysics.maxSpeed)
      {
        carPhysics.frontLeftCollider.brakeTorque = 0;
        carPhysics.frontLeftCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
        carPhysics.frontRightCollider.brakeTorque = 0;
        carPhysics.frontRightCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
        carPhysics.rearLeftCollider.brakeTorque = 0;
        carPhysics.rearLeftCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
        carPhysics.rearRightCollider.brakeTorque = 0;
        carPhysics.rearRightCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
      }
      else
      {
        carPhysics.frontLeftCollider.motorTorque = 0;
        carPhysics.frontRightCollider.motorTorque = 0;
        carPhysics.rearLeftCollider.motorTorque = 0;
        carPhysics.rearRightCollider.motorTorque = 0;
      }
    }
  }

  public void GoReverse()
  {
    carPhysics.isDrifting = Mathf.Abs(localVelocityX) > 2.5f;
    
    throttleAxis = throttleAxis - (Time.deltaTime * 3f);
    if (throttleAxis < -1f) throttleAxis = -1f;

    if (localVelocityZ > 1f)
    {
      Brakes();
    }
    else
    {
      if (Mathf.Abs(Mathf.RoundToInt(carPhysics.carSpeed)) < carPhysics.maxReverseSpeed)
      {
        carPhysics.frontLeftCollider.brakeTorque = 0;
        carPhysics.frontLeftCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
        carPhysics.frontRightCollider.brakeTorque = 0;
        carPhysics.frontRightCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
        carPhysics.rearLeftCollider.brakeTorque = 0;
        carPhysics.rearLeftCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
        carPhysics.rearRightCollider.brakeTorque = 0;
        carPhysics.rearRightCollider.motorTorque = (carPhysics.accelerationMultiplier * 50f) * throttleAxis;
      }
      else
      {
        carPhysics.frontLeftCollider.motorTorque = 0;
        carPhysics.frontRightCollider.motorTorque = 0;
        carPhysics.rearLeftCollider.motorTorque = 0;
        carPhysics.rearRightCollider.motorTorque = 0;
      }
    }
  }

  public void ThrottleOff()
  {
    carPhysics.frontLeftCollider.motorTorque = 0;
    carPhysics.frontRightCollider.motorTorque = 0;
    carPhysics.rearLeftCollider.motorTorque = 0;
    carPhysics.rearRightCollider.motorTorque = 0;
  }

  public void DecelerateCar()
  {
    carPhysics.isDrifting = Mathf.Abs(localVelocityX) > 2.5f;
    
    if (throttleAxis != 0f)
    {
      if (throttleAxis > 0f)
        throttleAxis = throttleAxis - (Time.deltaTime * 10f);
      else if (throttleAxis < 0f)
        throttleAxis = throttleAxis + (Time.deltaTime * 10f);
      
      if (Mathf.Abs(throttleAxis) < 0.15f)
        throttleAxis = 0f;
    }
    
    carRigidbody.linearVelocity = carRigidbody.linearVelocity * (1f / (1f + (0.025f * carPhysics.decelerationMultiplier)));
    ThrottleOff();
    
    if (carRigidbody.linearVelocity.magnitude < 0.25f)
    {
      carRigidbody.linearVelocity = Vector3.zero;
      CancelInvoke("DecelerateCar");
    }
  }

  public void Brakes()
  {
    carPhysics.frontLeftCollider.brakeTorque = carPhysics.brakeForce;
    carPhysics.frontRightCollider.brakeTorque = carPhysics.brakeForce;
    carPhysics.rearLeftCollider.brakeTorque = carPhysics.brakeForce;
    carPhysics.rearRightCollider.brakeTorque = carPhysics.brakeForce;
  }

  public float GetLocalVelocityX() => localVelocityX;
}


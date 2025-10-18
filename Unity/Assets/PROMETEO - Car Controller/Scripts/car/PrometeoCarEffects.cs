using System;
using UnityEngine;
using UnityEngine.UI;

public class PrometeoCarEffects : MonoBehaviour
{
  [Header("EFFECTS")]
  public bool useEffects = false;
  public ParticleSystem RLWParticleSystem;
  public ParticleSystem RRWParticleSystem;
  public TrailRenderer RLWTireSkid;
  public TrailRenderer RRWTireSkid;

  [Header("UI")]
  public bool useUI = false;
  public Text carSpeedText;

  [Header("SOUNDS")]
  public bool useSounds = false;
  public AudioSource carEngineSound;
  public AudioSource tireScreechSound;
  private float initialCarEngineSoundPitch;

  [Header("WHEEL MESHES")]
  public GameObject frontLeftMesh;
  public GameObject frontRightMesh;
  public GameObject rearLeftMesh;
  public GameObject rearRightMesh;

  [Header("WHEEL COLLIDERS")]
  public WheelCollider frontLeftCollider;
  public WheelCollider frontRightCollider;
  public WheelCollider rearLeftCollider;
  public WheelCollider rearRightCollider;

  private PrometeoCarPhysics carPhysics;
  private Rigidbody carRigidbody;

  void Start()
  {
    carPhysics = GetComponent<PrometeoCarPhysics>();
    carRigidbody = GetComponent<Rigidbody>();

    if (carEngineSound != null)
      initialCarEngineSoundPitch = carEngineSound.pitch;

    if (useUI)
      InvokeRepeating("CarSpeedUI", 0f, 0.1f);
    else if (!useUI && carSpeedText != null)
      carSpeedText.text = "0";

    if (useSounds)
      InvokeRepeating("CarSounds", 0f, 0.1f);
    else
      StopAllSounds();

    if (!useEffects)
      DisableAllEffects();
  }

  void Update()
  {
    AnimateWheelMeshes();
  }

  public void CarSpeedUI()
  {
    if (useUI)
    {
      try
      {
        float absoluteCarSpeed = Mathf.Abs(carPhysics.carSpeed);
        carSpeedText.text = Mathf.RoundToInt(absoluteCarSpeed).ToString();
      }
      catch (Exception ex)
      {
        Debug.LogWarning(ex);
      }
    }
  }

  public void CarSounds()
  {
    if (useSounds)
    {
      try
      {
        if (carEngineSound != null)
        {
          float engineSoundPitch = initialCarEngineSoundPitch + (Mathf.Abs(carRigidbody.linearVelocity.magnitude) / 25f);
          carEngineSound.pitch = engineSoundPitch;
        }
        
        if ((carPhysics.isDrifting) || (carPhysics.isTractionLocked && Mathf.Abs(carPhysics.carSpeed) > 12f))
        {
          if (!tireScreechSound.isPlaying)
            tireScreechSound.Play();
        }
        else if ((!carPhysics.isDrifting) && (!carPhysics.isTractionLocked || Mathf.Abs(carPhysics.carSpeed) < 12f))
        {
          tireScreechSound.Stop();
        }
      }
      catch (Exception ex)
      {
        Debug.LogWarning(ex);
      }
    }
    else
    {
      StopAllSounds();
    }
  }

  public void DriftCarPS()
  {
    if (useEffects)
    {
      try
      {
        if (carPhysics.isDrifting)
        {
          RLWParticleSystem.Play();
          RRWParticleSystem.Play();
        }
        else
        {
          RLWParticleSystem.Stop();
          RRWParticleSystem.Stop();
        }
      }
      catch (Exception ex)
      {
        Debug.LogWarning(ex);
      }

      try
      {
        if ((carPhysics.isTractionLocked || Mathf.Abs(carPhysics.GetLocalVelocityX()) > 5f) && 
            Mathf.Abs(carPhysics.carSpeed) > 12f)
        {
          RLWTireSkid.emitting = true;
          RRWTireSkid.emitting = true;
        }
        else
        {
          RLWTireSkid.emitting = false;
          RRWTireSkid.emitting = false;
        }
      }
      catch (Exception ex)
      {
        Debug.LogWarning(ex);
      }
    }
    else
    {
      DisableAllEffects();
    }
  }

  void AnimateWheelMeshes()
  {
    try
    {
      Quaternion FLWRotation;
      Vector3 FLWPosition;
      frontLeftCollider.GetWorldPose(out FLWPosition, out FLWRotation);
      frontLeftMesh.transform.position = FLWPosition;
      frontLeftMesh.transform.rotation = FLWRotation;

      Quaternion FRWRotation;
      Vector3 FRWPosition;
      frontRightCollider.GetWorldPose(out FRWPosition, out FRWRotation);
      frontRightMesh.transform.position = FRWPosition;
      frontRightMesh.transform.rotation = FRWRotation;

      Quaternion RLWRotation;
      Vector3 RLWPosition;
      rearLeftCollider.GetWorldPose(out RLWPosition, out RLWRotation);
      rearLeftMesh.transform.position = RLWPosition;
      rearLeftMesh.transform.rotation = RLWRotation;

      Quaternion RRWRotation;
      Vector3 RRWPosition;
      rearRightCollider.GetWorldPose(out RRWPosition, out RRWRotation);
      rearRightMesh.transform.position = RRWPosition;
      rearRightMesh.transform.rotation = RRWRotation;
    }
    catch (Exception ex)
    {
      Debug.LogWarning(ex);
    }
  }

  private void StopAllSounds()
  {
    if (carEngineSound != null && carEngineSound.isPlaying)
      carEngineSound.Stop();
    if (tireScreechSound != null && tireScreechSound.isPlaying)
      tireScreechSound.Stop();
  }

  private void DisableAllEffects()
  {
    if (RLWParticleSystem != null)
      RLWParticleSystem.Stop();
    if (RRWParticleSystem != null)
      RRWParticleSystem.Stop();
    if (RLWTireSkid != null)
      RLWTireSkid.emitting = false;
    if (RRWTireSkid != null)
      RRWTireSkid.emitting = false;
  }
}


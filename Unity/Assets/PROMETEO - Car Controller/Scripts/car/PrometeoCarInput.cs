using System;
using UnityEngine;

public class PrometeoCarInput : MonoBehaviour
{
  [Header("CONTROLS")]
  [HideInInspector] public bool useTouchControls = false;
  [HideInInspector] public GameObject throttleButton;
  [HideInInspector] public GameObject reverseButton;
  [HideInInspector] public GameObject turnRightButton;
  [HideInInspector] public GameObject turnLeftButton;
  [HideInInspector] public GameObject handbrakeButton;

  private PrometeoTouchInput throttlePTI;
  private PrometeoTouchInput reversePTI;
  private PrometeoTouchInput turnRightPTI;
  private PrometeoTouchInput turnLeftPTI;
  private PrometeoTouchInput handbrakePTI;
  private bool touchControlsSetup = false;

  private PrometeoCarPhysics carPhysics;
  private PrometeoCarEffects carEffects;

  void Start()
  {
    carPhysics = GetComponent<PrometeoCarPhysics>();
    carEffects = GetComponent<PrometeoCarEffects>();

    // Check if PrometeoInputHandler exists - if so, disable this component
    // to avoid conflicts with the custom input handler
    if (GetComponent<PrometeoInputHandler>() != null || GetComponent<InputManager>() != null)
    {
      Debug.Log("PrometeoCarInput: Detected custom input handler, disabling default input.");
      this.enabled = false;
      return;
    }

    if (useTouchControls)
    {
      SetupTouchControls();
    }
  }

  void Update()
  {
    if (useTouchControls && touchControlsSetup)
    {
      HandleTouchControls();
    }
    else
    {
      HandleKeyboardControls();
    }
  }

  private void SetupTouchControls()
  {
    if (throttleButton != null && reverseButton != null &&
        turnRightButton != null && turnLeftButton != null &&
        handbrakeButton != null)
    {
      throttlePTI = throttleButton.GetComponent<PrometeoTouchInput>();
      reversePTI = reverseButton.GetComponent<PrometeoTouchInput>();
      turnLeftPTI = turnLeftButton.GetComponent<PrometeoTouchInput>();
      turnRightPTI = turnRightButton.GetComponent<PrometeoTouchInput>();
      handbrakePTI = handbrakeButton.GetComponent<PrometeoTouchInput>();
      touchControlsSetup = true;
    }
    else
    {
      Debug.LogWarning("Touch controls are not completely set up. You must drag and drop your scene buttons in the PrometeoCarController component.");
    }
  }

  private void HandleTouchControls()
  {
    if (throttlePTI.buttonPressed)
    {
      CancelInvoke("DecelerateCar");
      carPhysics.SetDecelerating(false);
      carPhysics.GoForward();
    }

    if (reversePTI.buttonPressed)
    {
      CancelInvoke("DecelerateCar");
      carPhysics.SetDecelerating(false);
      carPhysics.GoReverse();
    }

    if (turnLeftPTI.buttonPressed)
    {
      carPhysics.TurnLeft();
    }

    if (turnRightPTI.buttonPressed)
    {
      carPhysics.TurnRight();
    }

    if (handbrakePTI.buttonPressed)
    {
      CancelInvoke("DecelerateCar");
      carPhysics.SetDecelerating(false);
      carPhysics.Handbrake();
    }

    if (!handbrakePTI.buttonPressed)
    {
      carPhysics.RecoverTraction();
    }

    if (!throttlePTI.buttonPressed && !reversePTI.buttonPressed)
    {
      carPhysics.ThrottleOff();
    }

    if (!reversePTI.buttonPressed && !throttlePTI.buttonPressed && 
        !handbrakePTI.buttonPressed && !carPhysics.IsDecelerating())
    {
      InvokeRepeating("DecelerateCar", 0f, 0.1f);
      carPhysics.SetDecelerating(true);
    }

    if (!turnLeftPTI.buttonPressed && !turnRightPTI.buttonPressed && 
        carPhysics.GetSteeringAxis() != 0f)
    {
      carPhysics.ResetSteeringAngle();
    }

    // Update effects
    carEffects.DriftCarPS();
  }

  private void HandleKeyboardControls()
  {
    // Jump and forward movement now handled by PrometeoInputHandler
    // W key input disabled to prevent conflicts with auto-move system

    if (Input.GetKey(KeyCode.A))
    {
      carPhysics.TurnLeft();
    }

    if (Input.GetKey(KeyCode.D))
    {
      carPhysics.TurnRight();
    }

    if (Input.GetKey(KeyCode.Space))
    {
      carPhysics.Jump();
    }

    if (Input.GetKeyUp(KeyCode.Space))
    {
      carPhysics.RecoverTraction();
    }

    if (!Input.GetKey(KeyCode.S))
    {
      CancelInvoke("DecelerateCar");
      carPhysics.SetDecelerating(false);
      carPhysics.Handbrake();
    }

    if (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && 
        carPhysics.GetSteeringAxis() != 0f)
    {
      carPhysics.ResetSteeringAngle();
    }

    // Update effects
    carEffects.DriftCarPS();
  }

  private void DecelerateCar()
  {
    carPhysics.DecelerateCar();
    carEffects.DriftCarPS();
  }
}


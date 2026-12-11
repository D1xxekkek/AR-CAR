using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class CarMobileController : MonoBehaviour
{
    [Header("Input Actions (из CarControls)")]
    public InputActionAsset inputActions;

    [Header("UI контейнер")]
    public GameObject mobileControls;

    [Header("AR объекты (как в CarARController)")]
    public ARRaycastManager raycastManager;
    public GameObject carPrefab;
    public GameObject reticlePrefab;

    [Header("Параметры машинки")]
    public float moveSpeed = 0.6f;
    public float boostSpeed = 1.3f;
    public float turnSpeed = 10f;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction tapOnAction;
    private InputAction tapOffAction;

    private GameObject spawnedReticle;
    private GameObject spawnedCar;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        var playerMap = inputActions.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
        jumpAction = playerMap.FindAction("Jump");
        tapOnAction = playerMap.FindAction("TapOn");
        tapOffAction = playerMap.FindAction("TapOff");
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Start()
    {
        if (raycastManager == null)
            raycastManager = FindAnyObjectByType<ARRaycastManager>();

        if (reticlePrefab != null)
        {
            spawnedReticle = Instantiate(reticlePrefab);
            spawnedReticle.SetActive(false);
        }
    }

    void Update()
    {
        HandleMobileControlsToggle();
        HandleReticleAndSpawn();
        HandleCarMovement();
    }

    void HandleMobileControlsToggle()
    {
        if (mobileControls == null) return;

        if (!mobileControls.activeSelf && tapOnAction.WasPerformedThisFrame())
        {
            mobileControls.SetActive(true);
        }
        else if (mobileControls.activeSelf && tapOffAction.WasPerformedThisFrame())
        {
            mobileControls.SetActive(false);
        }
    }

    void HandleReticleAndSpawn()
    {
        if (raycastManager == null || spawnedReticle == null || spawnedCar != null) return;

        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            spawnedReticle.SetActive(true);
            spawnedReticle.transform.position = hitPose.position;
            spawnedReticle.transform.rotation = hitPose.rotation;

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
                if (touchPos.y > Screen.height * 0.35f)
                {
                    spawnedCar = Instantiate(carPrefab, hitPose.position, hitPose.rotation);
                    spawnedReticle.SetActive(false);
                }
            }
        }
        else
        {
            spawnedReticle.SetActive(false);
        }
    }

    void HandleCarMovement()
    {
        if (spawnedCar == null) return;

        Vector2 input = moveAction.ReadValue<Vector2>();
        if (input.sqrMagnitude < 0.01f) return;

        Transform cam = Camera.main.transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;

        Vector3 moveDir = (forward * input.y + right * input.x).normalized;
        float currentSpeed = jumpAction.IsPressed() ? boostSpeed : moveSpeed;

        spawnedCar.transform.position += moveDir * currentSpeed * input.magnitude * Time.deltaTime;
        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        spawnedCar.transform.rotation = Quaternion.Slerp(spawnedCar.transform.rotation, targetRot, turnSpeed * Time.deltaTime);
    }
}
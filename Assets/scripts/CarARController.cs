using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class CarARController : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject carPrefab;
    public GameObject reticlePrefab;
    public float moveSpeed = 0.35f;
    public float turnSpeed = 8f;

    private GameObject currentCar;
    private GameObject reticle;
    private Vector3 moveTarget;
    private bool isMoving;
    private bool hasPoint;
    private Pose currentPose;

    void Start()
    {
        if (reticlePrefab != null)
        {
            reticle = Instantiate(reticlePrefab);
            reticle.SetActive(false);
        }
    }

    void Update()
    {
        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        List<ARRaycastHit> hits = new List<ARRaycastHit>();

        if (raycastManager.Raycast(center, hits, TrackableType.PlaneWithinPolygon))
        {
            ARPlane plane = hits[0].trackable as ARPlane;
            if (plane != null && plane.alignment == PlaneAlignment.HorizontalUp)
            {
                currentPose = hits[0].pose;
                hasPoint = true;

                if (reticle != null)
                {
                    reticle.SetActive(true);
                    reticle.transform.SetPositionAndRotation(currentPose.position, currentPose.rotation);
                }
            }
            else
            {
                hasPoint = false;
                if (reticle != null) reticle.SetActive(false);
            }
        }
        else
        {
            hasPoint = false;
            if (reticle != null) reticle.SetActive(false);
        }

        if (hasPoint && Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
            {
                if (currentCar == null)
                {
                    currentCar = Instantiate(carPrefab, currentPose.position, currentPose.rotation);
                }
                else
                {
                    moveTarget = currentPose.position;
                    isMoving = true;
                }
            }
        }

        if (currentCar != null && isMoving)
        {
            Vector3 dir = moveTarget - currentCar.transform.position;
            dir.y = 0f;

            if (dir.magnitude < 0.02f)
            {
                isMoving = false;
                return;
            }

            Quaternion lookRot = Quaternion.LookRotation(dir);
            currentCar.transform.rotation = Quaternion.Slerp(currentCar.transform.rotation, lookRot, turnSpeed * Time.deltaTime);
            currentCar.transform.position = Vector3.MoveTowards(currentCar.transform.position, moveTarget, moveSpeed * Time.deltaTime);
        }
    }
}
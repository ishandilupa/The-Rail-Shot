using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 15f;
    public float laneSwitchSpeed = 15f;
    public float laneWidth = 3f;

    private int currentLane = 1; // 0 = Left, 1 = Center, 2 = Right
    private Vector3 targetPosition;

    [Header("Input Settings")]
    private Vector2 swipeStartPos;
    private float minSwipeDistance = 50f;

    [Header("Shooting Settings")]
    public GameObject projectilePrefab; // Consider an Object Pool in production
    public Transform firePoint;
    public float projectileSpeed = 50f;

    private Camera mainCam;

    void Start()
    {
        targetPosition = transform.position;
        mainCam = Camera.main;
    }

    void Update()
    {
        // Continuous Forward Movement
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        HandleInput();

        // Smooth Lane Switching (Only modifying X axis for lanes)
        targetPosition.z = transform.position.z; 
        targetPosition.y = transform.position.y;
        transform.position = Vector3.Lerp(transform.position, targetPosition, laneSwitchSpeed * Time.deltaTime);
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            swipeStartPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 swipeEndPos = Input.mousePosition;
            Vector2 swipeDelta = swipeEndPos - swipeStartPos;

            // Differentiate between swipe and tap
            if (swipeDelta.magnitude > minSwipeDistance)
            {
                // Swipe detected: Check for horizontal swipe
                if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
                {
                    if (swipeDelta.x < 0 && currentLane > 0)
                    {
                        currentLane--; // Swipe Left
                        targetPosition.x -= laneWidth;
                    }
                    else if (swipeDelta.x > 0 && currentLane < 2)
                    {
                        currentLane++; // Swipe Right
                        targetPosition.x += laneWidth;
                    }
                }
            }
            else
            {
                // Tap detected: Try to shoot
                HandleTapShoot(swipeEndPos);
            }
        }
    }

    private void HandleTapShoot(Vector2 tapPosition)
    {
        Ray ray = mainCam.ScreenPointToRay(tapPosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag("Enemy"))
            {
                ShootAt(hit.point);
            }
        }
    }

    private void ShootAt(Vector3 targetPos)
    {
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        projectile.transform.LookAt(targetPos);
        
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = projectile.transform.forward * projectileSpeed;
        }
    }
}

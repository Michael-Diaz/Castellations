using UnityEngine;
using UnityEngine.InputSystem;

public class Controller_TowerTracker : MonoBehaviour
{
    private Camera projection_camera;

    private Vector3 projection_target;
    private GameObject projection_targetVisual;

    private Vector3 projection_targetOverride;
    [SerializeField] private Transform projection_targetFallback;

    [Header("Tracking Variables")]
    [SerializeField] private float tracking_speed;

    private bool is_trackingOverridden;

    [Header("Tower Features (Non-Ring)")]
    [SerializeField] private Transform tower_ancillary;
    [SerializeField] private Transform tower_hinge;

    [Header("Tower Features (Rings)")]
    [SerializeField] private Transform tower_ringX;
    [SerializeField] private Transform tower_ringY;
    [SerializeField] private Transform tower_ringZ;

    private bool is_initialized = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        projection_camera = Camera.main;

        // Commented out due to not needing this anymore; uncomment to have a debug sphere drawn at the mouse position
        // projection_targetVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        // projection_targetVisual.transform.localScale = Vector3.one * 0.2f;
        // Destroy(projection_targetVisual.GetComponent<Collider>());

        if (!is_initialized)
        {
            // Debug.LogWarning($"Issue with Controller_Tracker component initialization on GameObject \"{gameObject.name}\"");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!is_trackingOverridden)
        {
            Ray ray = projection_camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
                projection_target = Vector3.Lerp(projection_target, hit.point, tracking_speed * 1.5f);
            else
                projection_target = Vector3.Lerp(projection_target, projection_targetFallback.position, tracking_speed);
        }
        else
            projection_target = Vector3.Lerp(projection_target, projection_targetOverride, tracking_speed * 1.5f);


        float angle_x = 90.0f - (Mathf.Acos((tower_ancillary.position.y - projection_target.y) /
                                      (Mathf.Sqrt(Mathf.Pow(tower_ancillary.position.x - projection_target.x, 2) + Mathf.Pow(tower_ancillary.position.y - projection_target.y, 2) + Mathf.Pow(tower_ancillary.position.z - projection_target.z, 2)))) *
                                       Mathf.Rad2Deg);
        angle_x *= -1.0f;

        float angle_y = Mathf.Acos((tower_ancillary.position.z - projection_target.z) /
                           (Mathf.Sqrt((Mathf.Pow(tower_ancillary.position.x - projection_target.x, 2)) + (Mathf.Pow(tower_ancillary.position.z - projection_target.z, 2))))) *
                           Mathf.Rad2Deg;
        angle_y *= tower_ancillary.position.x >= projection_target.x ? 1.0f : -1.0f;

        // TODO: These two lines are for fucking around, probably might want to revisit them to make it neater sometime
        tower_ringX.rotation = Quaternion.Euler(0.0f, angle_x, angle_y);
        tower_ringY.rotation = Quaternion.Euler(angle_y, 0.0f, angle_x);

        tower_ringZ.rotation = Quaternion.Euler(angle_x + 45.0f, angle_y, -90.0f);
        tower_hinge.rotation = Quaternion.Euler(0.0f, angle_y + 90.0f, 0.0f);

        // projection_targetVisual.transform.position = projection_target;
    }

    public void ToggleTrackingOverride(bool set_trackingOverride)
    {
        is_trackingOverridden = set_trackingOverride;
    }

    public void SetTrackingPoint(Vector3 projection_targetNew)
    {
        projection_targetOverride = projection_targetNew;
    }
}

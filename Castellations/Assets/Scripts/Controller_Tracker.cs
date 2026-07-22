using UnityEngine;
using UnityEngine.InputSystem;

public class Controller_Tracker : MonoBehaviour
{
    private Camera projection_camera;

    private GameObject projection_target;

    [SerializeField] private Transform tower_ancillary;
    [SerializeField] private Transform tower_hinge;

    [SerializeField] private Transform tower_ringX;
    [SerializeField] private Transform tower_ringY;
    [SerializeField] private Transform tower_ringZ;

    private bool is_initialized = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        projection_camera = Camera.main;

        // Commented out due to not needing this anymore; uncomment to have a debug sphere drawn at the mouse position
        // projection_target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        // projection_target.transform.localScale = Vector3.one * 0.2f;
        // Destroy(projection_target.GetComponent<Collider>());

        if (!is_initialized)
            Debug.LogWarning($"Issue with Controller_Tracker component initialization on GameObject \"{gameObject.name}\"");
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = projection_camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            Vector3 hitPoint = hit.point;

            float angle_x = 0.0f;
            float angle_y = 0.0f;

            angle_x = 90.0f - (Mathf.Acos((tower_ancillary.position.y - hit.point.y) / 
                                          (Mathf.Sqrt(Mathf.Pow(tower_ancillary.position.x - hit.point.x, 2) + Mathf.Pow(tower_ancillary.position.y - hit.point.y, 2) + Mathf.Pow(tower_ancillary.position.z - hit.point.z, 2)))) * 
                                           Mathf.Rad2Deg);
            angle_x *= -1.0f;

            angle_y = Mathf.Acos((tower_ancillary.position.z - hit.point.z) / 
                               (Mathf.Sqrt((Mathf.Pow(tower_ancillary.position.x - hit.point.x, 2)) + (Mathf.Pow(tower_ancillary.position.z - hit.point.z, 2))))) * 
                               Mathf.Rad2Deg;
            angle_y *= tower_ancillary.position.x >= hit.point.x ? 1.0f : -1.0f;

            // TODO: These two lines are for fucking around, probably might want to revisit them to make it neater sometime
            tower_ringX.rotation = Quaternion.Euler(0.0f, angle_x, angle_y);
            tower_ringY.rotation = Quaternion.Euler(angle_y, 0.0f, angle_x);

            tower_ringZ.rotation = Quaternion.Euler(angle_x + 45.0f, angle_y, -90.0f);
            tower_hinge.rotation = Quaternion.Euler(0.0f, angle_y + 90.0f, 0.0f);

            // projection_target.transform.position = hitPoint;
        }
    }
}

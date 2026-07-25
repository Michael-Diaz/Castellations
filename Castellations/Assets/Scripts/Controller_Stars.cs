using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controller_Stars : MonoBehaviour
{
    [SerializeField] private Controller_TowerTracker tower;

    [Header("Hierarchy References")]
    [SerializeField] private GameObject star_prefab;

    [SerializeField] private Transform star_container;
    [SerializeField] private Transform star_containerMoving;

    [SerializeField] private RectTransform star_canvas;

    [Header("Star Variables")]
    [SerializeField] private int star_total;
    [SerializeField] private float star_distance;

    private List<Star> stars;
    private bool are_starsFallen;

    private InputAction action_press;
    private InputAction action_delta;
    private bool is_dragging;

    [SerializeField] private bool test_runMethod;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stars = new List<Star>();

        for (int i = 0; i < star_total; i++)
        {
            GameObject star_instance = Instantiate(star_prefab, star_container.transform);
            star_instance.transform.position = star_instance.transform.position + (Random.onUnitSphere * Random.Range(0.0f, star_distance));

            if (i < star_total / 3.0f)
            {
                Star star_instanceScript = star_instance.GetComponent<Star>();
                star_instanceScript.Initialize(star_canvas);

                stars.Add(star_instanceScript);
            }
        }

        tower.SetTrackingPoint(new Vector3(0.0f, 1.0f, -0.4f));
    }

    private void Awake()
    {
        action_press = new InputAction(name: "Press", binding: "<Mouse>/rightButton");
        action_press.performed += context => is_dragging = true;
        action_press.canceled += context => is_dragging = false;

        action_delta = new InputAction(name: "Delta", binding: "<Pointer>/delta");
    }

    // Update is called once per frame
    void Update()
    {
        if (is_dragging)
        {
            Vector2 delta = action_delta.ReadValue<Vector2>();

            float input_x = delta.x * 0.2f;
            float input_y = delta.y * 0.2f;

            star_containerMoving.Rotate(Vector3.up, -input_x, Space.World);
            star_containerMoving.Rotate(Vector3.right, input_y, Space.World);
        }

        if (test_runMethod)
        {
            TestMethod();
            test_runMethod = false;
        }
    }

    private void TestMethod()
    {
        StartCoroutine(ReparentStars());
    }

    private IEnumerator ReparentStars()
    {
        tower.ToggleTrackingOverride(!are_starsFallen);

        // Change the height of the stars
        // If they are already fallen, unparent them from the moving container before they move
        // Also reset the rotation of the moving container
        foreach (Star star in stars)
        {
            if (are_starsFallen)
                star.transform.parent = star_container;

            star.ChangeHeight();
        }

        if (are_starsFallen)
            star_containerMoving.rotation = Quaternion.identity;

        yield return new WaitForSeconds(2.5f);

        // If the stars have just fallen, parent them to the moving container
        if (!are_starsFallen)
        {
            foreach (Star star in stars)
                star.transform.parent = star_containerMoving;
        }

        // Modify state of whether or not stars are fallen
        // Enable or disable the manual rotation of the moving container respectively
        are_starsFallen = !are_starsFallen;
        ToggleDragRotation(are_starsFallen);
    }

    private void ToggleDragRotation(bool is_rotatable)
    {
        if (is_rotatable)
        {
            action_press.Enable();
            action_delta.Enable();
        }
        else
        {
            action_press.Disable();
            action_delta.Disable();
        }
    }
}

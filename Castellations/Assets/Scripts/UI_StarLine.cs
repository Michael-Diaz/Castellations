using UnityEngine;

public class UI_StarLine : MonoBehaviour
{
    private RectTransform line_transform;

    private Transform point_from;
    private Transform point_to;

    private bool is_initialized;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        line_transform = gameObject.GetComponent<RectTransform>();
    }

    public void Initialize(Transform line_start, Transform line_end)
    {
        point_from = line_start;
        point_to = line_end;

        is_initialized = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (is_initialized)
        {
            line_transform.sizeDelta = new Vector2(line_transform.sizeDelta.x, Vector2.Distance(point_from.position,
                                                                                                point_to.position));

            Vector3 line_transformAngleCalc = point_to.position - point_from.position;
            float line_transformAngleZ = (Mathf.Atan2(line_transformAngleCalc.y, line_transformAngleCalc.x) * Mathf.Rad2Deg) + 90.0f;

            line_transform.eulerAngles = new Vector3(line_transform.eulerAngles.x, line_transform.eulerAngles.y, line_transformAngleZ);
        }
    }
}

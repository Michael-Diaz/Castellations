using UnityEngine;

public class UI_StarLine : MonoBehaviour
{
    private RectTransform line_transform;

    private Transform point_from;
    private Transform point_to;

    [SerializeField] private float line_timerLength;
    private float line_timer;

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

    private void OnEnable()
    {
        Debug.Log($"Enabling UI_Starline");
        line_timer = line_timerLength;

        // Coroutine to fade the transparency
    }

    private void OnDisable()
    {
        Debug.Log($"Disabling UI_Starline");

        // Coroutine to fade the transparency
    }

    // Update is called once per frame
    void Update()
    {
        if (is_initialized)
        {
            float line_transformLength = Vector2.Distance(point_from.position, point_to.position);

            if (line_transformLength > 0.0f && line_timer > 0.0f)
                line_timer -= Time.deltaTime;

            float line_transformLengthLerp = Mathf.Lerp(line_transform.sizeDelta.y, line_transformLength, 1.0f - (line_timer / line_timerLength));
            float line_transformLengthSlow = Mathf.Clamp(line_transformLengthLerp, line_transformLengthLerp, line_transformLength);

            line_transform.sizeDelta = new Vector2(line_transform.sizeDelta.x, line_timer > 0.0f ? line_transformLengthSlow : line_transformLength);

            Vector3 line_transformAngleCalc = point_to.position - point_from.position;
            float line_transformAngleZ = (Mathf.Atan2(line_transformAngleCalc.y, line_transformAngleCalc.x) * Mathf.Rad2Deg) + 90.0f;

            line_transform.eulerAngles = new Vector3(line_transform.eulerAngles.x, line_transform.eulerAngles.y, line_transformAngleZ);
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UI_StarButton : MonoBehaviour
{
    private Transform star;
    private RectTransform star_canvas;
    private Image star_selectionIndicator;

    private Vector3 star_posOffset;

    [SerializeField] private float dragging_timerActivation;
    private float dragging_timer;
    private Plane dragging_plane;

    private bool is_dragging;
    private bool is_held;

    private InputAction action_position;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventTrigger event_trigger = gameObject.GetComponent<EventTrigger>();

        EventTrigger.Entry entry_pointerDown = new EventTrigger.Entry();
        entry_pointerDown.eventID = EventTriggerType.PointerDown;
        entry_pointerDown.callback.AddListener((event_data) => { OnPointerDown((PointerEventData) event_data); });
        event_trigger.triggers.Add(entry_pointerDown);

        EventTrigger.Entry entry_pointerUp = new EventTrigger.Entry();
        entry_pointerUp.eventID = EventTriggerType.PointerUp;
        entry_pointerUp.callback.AddListener((event_data) => { OnPointerUp((PointerEventData) event_data); });
        event_trigger.triggers.Add(entry_pointerUp);
    }

    private void Awake()
    {
        action_position = new InputAction(name: "Delta", binding: "<Pointer>/position");
    }

    private void OnEnable()
    {
        action_position.Enable();
    }

    private void OnDisable()
    {
        action_position.Disable();
    }

    public void Initialize(Transform ref_star, RectTransform ref_canvas)
    {
        star = ref_star;
        star_canvas = ref_canvas;
        star_selectionIndicator = transform.parent.GetChild(transform.GetSiblingIndex() - 1).GetChild(0).GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (is_held)
        {
            if (dragging_timer > 0.0f)
                dragging_timer -= Time.deltaTime;
            else
                is_dragging = true;
        }

        // Code for when the button is held
        if (is_dragging)
        {
            Vector2 action_positionSnapshot = action_position.ReadValue<Vector2>();

            Ray ray = Camera.main.ScreenPointToRay(action_positionSnapshot);
            if (dragging_plane.Raycast(ray, out float hit))
            {
                Vector3 dragging_planeHit = ray.GetPoint(hit);
                star.position = dragging_planeHit + star_posOffset;
            }
        }
    }

    void OnPointerDown(PointerEventData event_data)
    {
        Vector3 dragging_planeNormal = -Camera.main.transform.forward;
        dragging_plane = new Plane(dragging_planeNormal, star.position);

        Ray ray = Camera.main.ScreenPointToRay(event_data.position);
        if (dragging_plane.Raycast(ray, out float hit))
        {
            Vector3 star_posHit = ray.GetPoint(hit);
            star_posOffset = star.position - star_posHit;
        }

        // Set a timer to know when dragging behavior has began once registering OnPointerDown
        dragging_timer = dragging_timerActivation;
        is_held = true;
    }

    void OnPointerUp(PointerEventData event_data)
    {
        // Code for when the button is pressed, not held
        if (!is_dragging)
            star_canvas.GetComponent<Controller_Constellation>().ClickStar(gameObject.GetComponent<RectTransform>());

        is_dragging = false;
        is_held = false; 
    }

    public void ToggleIndicator(bool star_selectionIndicatorIsActive)
    {
        star_selectionIndicator.color = new Color(1.0f, 0.854902f, 0.0f, star_selectionIndicatorIsActive ? 1.0f : 0.0f);
    }
}

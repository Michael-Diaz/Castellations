using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Star : MonoBehaviour
{
    [SerializeField] private GameObject star_buttonPrefab;
    private GameObject star_button;
    private Image star_buttonVisual;

    private RectTransform star_buttonCanvas;

    [SerializeField] private AnimationCurve star_movementEasing;

    private Vector3 star_posSnapshot;
    private Vector3 star_posNew;

    private float star_fallDelay;
    private float star_fallDuration;
    private float star_fallTimer;

    private bool is_starMoving;
    private bool is_starFallen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void Initialize(RectTransform ref_canvas)
    {
        star_buttonCanvas = ref_canvas;
    }

    // Update is called once per frame
    void Update()
    {
        if (is_starMoving)
        {
            transform.position = Vector3.Lerp(star_posSnapshot, star_posNew, star_movementEasing.Evaluate(star_fallTimer / star_fallDuration));
            star_fallTimer += Time.deltaTime;

            if (star_fallTimer >= star_fallDuration)
            {
                is_starMoving = false;
                is_starFallen = !is_starFallen;

                if (is_starFallen)
                    StartCoroutine(ToggleButton(true));

                star_fallTimer = 0.0f;
            }

        }
        else if (is_starFallen && star_button != null)
        {
            Vector3 pos_viewPort = Camera.main.WorldToViewportPoint(transform.position);
            star_button.GetComponent<RectTransform>().anchoredPosition = new Vector2(pos_viewPort.x * star_buttonCanvas.sizeDelta.x,
                                                                                     pos_viewPort.y * star_buttonCanvas.sizeDelta.y);

            float star_buttonSize = (10.0f / Vector3.Distance(transform.position, Camera.main.transform.position)) * 15.0f;

            star_button.transform.GetChild(0).GetComponent<RectTransform>().sizeDelta = Vector2.one * star_buttonSize * (17.5f / 15.0f);
            star_button.transform.GetChild(0).GetChild(0).GetComponent<RectTransform>().sizeDelta = Vector2.one * star_buttonSize * (25.0f / 15.0f);
            star_button.transform.GetChild(1).GetComponent<RectTransform>().sizeDelta = Vector2.one * star_buttonSize;

            // star_button.GetComponent<RectTransform>().localScale = (Vector2.one * star_buttonSize / 15.0f); // This works for scale, BUT you'll need to recalculate the Update() math in UI_StarLine
        }
    }

    public void ChangeHeight()
    {
        star_posSnapshot = transform.position;
        star_posNew = star_posSnapshot + (Vector3.up * 8.0f * (is_starFallen ? 1.0f : -1.0f));

        star_fallDelay = Random.Range(0.0f, 0.5f);
        StartCoroutine(BeginMovement());
    }

    private IEnumerator BeginMovement()
    {
        if (is_starFallen)
            StartCoroutine(ToggleButton(false));

        yield return new WaitForSeconds(star_fallDelay);

        star_fallDuration = Random.Range(1.5f, 2.5f);
        is_starMoving = true;
    }

    private IEnumerator ToggleButton(bool showButtons)
    {
        if (showButtons)
        {
            if (star_button == null)
            {
                star_button = Instantiate(star_buttonPrefab, star_buttonCanvas);
                star_button.transform.GetChild(1).GetComponent<UI_StarButton>().Initialize(transform, star_buttonCanvas);
                star_buttonVisual = star_button.transform.GetChild(1).GetComponent<Image>();
            }

            star_button.SetActive(true);

            Color star_buttonVisualColor = star_buttonVisual.color;

            for (float i = 0.0f; i < star_fallDelay; i = i + (star_fallDelay / 10.0f))
            {
                star_buttonVisualColor.a += 0.1f;
                star_buttonVisual.color = star_buttonVisualColor;
                yield return new WaitForSeconds(star_fallDelay / 10.0f);
            }

            star_buttonVisualColor.a = 1.0f;
            star_buttonVisual.color = star_buttonVisualColor;
        }
        else
        {
            Color star_buttonVisualColor = star_buttonVisual.color;

            for (float i = 0.0f; i < star_fallDelay; i = i + (star_fallDelay / 10.0f))
            {
                star_buttonVisualColor.a -= 0.1f;
                star_buttonVisual.color = star_buttonVisualColor;
                yield return new WaitForSeconds(star_fallDelay / 10.0f);
            }

            star_buttonVisualColor.a = 0.0f;
            star_buttonVisual.color = star_buttonVisualColor;

            star_button.SetActive(false);
        }

        yield return null;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

    // Update is called once per frame
    void Update()
    {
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

        foreach (Star star in stars)
        {
            star.ChangeHeight();
        }

        yield return new WaitForSeconds(2.5f);

        foreach (Star star in stars)
        {
            if (are_starsFallen)
                star.transform.parent = star_container;
            else
                star.transform.parent = star_containerMoving;
        }

        if (are_starsFallen)
            star_containerMoving.rotation = Quaternion.identity;

        are_starsFallen = !are_starsFallen;
    }
}

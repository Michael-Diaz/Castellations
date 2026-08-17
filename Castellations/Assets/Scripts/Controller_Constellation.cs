using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Controller_Constellation : MonoBehaviour
{
    private struct ConstellationLine
    {
        public RectTransform line_start;
        public RectTransform line_end;
    }

    [SerializeField] private GameObject constellation_prefabLine;

    private GameObject constellation_prefabLineActive;
    private ConstellationLine constellation_pointsLineActive;
    private Dictionary<ConstellationLine, GameObject> constellation_parts; // eventually chnage the dictionary signature to map the UI_Line or whatever I end up calling it

    [SerializeField] private Transform constellation_container;
    [SerializeField] private int constellation_countMax;
    private int constellation_count = 0;

    private bool is_drawingLine;

    [SerializeField] private bool test_runMethod;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        constellation_parts = new Dictionary<ConstellationLine, GameObject>();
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

    public void ClickStar(RectTransform constellation_star)
    {
        // if a star is clicked, check if we're actively dealing with a line
        if (is_drawingLine)
        {
            constellation_pointsLineActive.line_start.GetComponent<UI_StarButton>().ToggleIndicator(false);

            // Complete the line
            if (constellation_star == constellation_pointsLineActive.line_start)
            {
                Destroy(constellation_prefabLineActive);

                constellation_prefabLineActive = null;
                constellation_pointsLineActive.line_start = null;

                is_drawingLine = false;

                return;
            }

            constellation_pointsLineActive.line_end = constellation_star;

            // add its entry to a dictionary if it doesn't exist (line -> pair of transforms that make up its end) & call the animation to stretch the line from point a to b
            if (!constellation_parts.Keys.Any(x => Vector2.Distance(x.line_start.position,
                                                                    x.line_end.position) ==
                                                   Vector2.Distance(constellation_pointsLineActive.line_start.position,
                                                                    constellation_pointsLineActive.line_end.position)))
            {
                constellation_parts.Add(constellation_pointsLineActive, constellation_prefabLineActive);

                constellation_prefabLineActive.GetComponent<UI_StarLine>().Initialize(constellation_pointsLineActive.line_start, constellation_pointsLineActive.line_end);

                // call animation on the line to stretch the prefab
            }
            else
            {
                ConstellationLine match_line = constellation_parts.Keys.FirstOrDefault(x => Vector2.Distance(x.line_start.position,
                                                                                                             x.line_end.position) ==
                                                                                            Vector2.Distance(constellation_pointsLineActive.line_start.position,
                                                                                                             constellation_pointsLineActive.line_end.position));

                // if it does exist, erase the line's entry from the dictionary & call the animation to erase the line  
                GameObject match_prefab = constellation_parts[match_line];
                constellation_parts.Remove(match_line);

                Destroy(match_prefab);
            }

            is_drawingLine = false;
        }
        else
        {
            // if we aren't actively dealing with a line, instantiate a prefab at the location passed
            is_drawingLine = true;

            constellation_prefabLineActive = Instantiate(constellation_prefabLine, constellation_star.transform);

            // Use this line when taking all the lines of a constellation and moving them
            //constellation_prefabLineActive.transform.parent = constellation_container.GetChild(constellation_count).GetChild(0);

            constellation_pointsLineActive = new ConstellationLine();
            constellation_pointsLineActive.line_start = constellation_star;

            constellation_star.GetComponent<UI_StarButton>().ToggleIndicator(true);
        }     
    }

    // This will be a test for moving the completed constellation off to the corner
    private void TestMethod()
    {
        constellation_count++;
    }
}

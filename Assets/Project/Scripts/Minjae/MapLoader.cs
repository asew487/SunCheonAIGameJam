using UnityEngine;
using System.Collections.Generic;

public class MapLoader : MonoBehaviour
{
    [SerializeField] Transform playerCamera;
    [SerializeField] List<GameObject> mapStages = new List<GameObject>();
    [SerializeField] Transform startMapTransform;
    [SerializeField] float loadMapVerticalRange;
    [SerializeField] float loadRange;

    private int stageIndex;
    private Transform currentMapTransform;
    private ObjectSpawner objectSpawner;

    void Start()
    {
        objectSpawner = FindAnyObjectByType<ObjectSpawner>();
        for(int i = 0; i < 3; i++)
        {
            if (currentMapTransform == null)
            {
                LoadMap(startMapTransform.position);
            }
            else
            {
                Vector3 loadPos = currentMapTransform.position - new Vector3(0, loadMapVerticalRange, 0);

                LoadMap(loadPos);
            }
        }
    }

    void Update()
    {
        //CheckVerticalLoadRange();
    }

    private void CheckVerticalLoadRange()
    {
        float verticalPos = playerCamera.transform.position.y;
        float mapVerticalPos = currentMapTransform.position.y + loadRange;

        if (verticalPos < mapVerticalPos)
        {
            // ¸Ê »ý¼º
            Vector3 loadPos = currentMapTransform.position - new Vector3(0, loadMapVerticalRange, 0);

            LoadMap(loadPos);
        }
    }

    private void LoadMap(Vector3 loadPos)
    {
        if (stageIndex >= mapStages.Count)
        {
            stageIndex = mapStages.Count - 1;
        }

        GameObject map = Instantiate(mapStages[stageIndex], loadPos, Quaternion.identity);
        currentMapTransform = map.transform;
        objectSpawner.GenerateMap(currentMapTransform, stageIndex);
        stageIndex++;
    }
}
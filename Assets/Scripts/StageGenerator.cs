using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageGenerator : MonoBehaviour
{
    public GameObject[] terrainPrefabs;
    public int startLength = 10;
    public float tileSize = 5f;
    private int lastGeneratedZ = 0;

    // Start is called before the first frame update
    void Start()
    {
        GenerateInitialStage();
    }

    void GenerateInitialStage()
    {
        for (int i = 0; i < startLength; i++)
        {
            GenerateNextRow();
        }
    }

    public void GenerateNextRow()
    {
        int randomIndex = Random.Range(0, terrainPrefabs.Length);
        GameObject terrain = Instantiate(terrainPrefabs[randomIndex], new Vector3(0, 0, lastGeneratedZ * tileSize), Quaternion.identity);
        lastGeneratedZ++;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

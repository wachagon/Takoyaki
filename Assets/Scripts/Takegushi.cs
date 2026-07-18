using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Takegushi : MonoBehaviour
{
    public GameObject takegushiPrefab;
    public Transform parentObject;
    public int gridSize = 5;
    public float spacing = 1.8f;
    public float startHeight = 10f;
    public float dropHeight = 8f;
    public float fallSpeed = 5f;
    public float riseSpeed = 8f;
    public float initialGenerateInterval = 3f;
    public float minGenerateInterval = 0.1f;
    public float speedUpFactor = 1f;
    public float GenerateSpeedIncreaseRate = 100f;

    private float currentGenerateInterval;
    private float elapsedTime = 0f;

    // Start is called before the first frame update
    void Start()
    {
        currentGenerateInterval = initialGenerateInterval;
        StartCoroutine(GenerateLoop());
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        float newInterval = initialGenerateInterval - (elapsedTime / GenerateSpeedIncreaseRate) * speedUpFactor;
        currentGenerateInterval = Mathf.Max(newInterval, minGenerateInterval);
    }

    IEnumerator GenerateLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(currentGenerateInterval);
            GenerateTakegushi();
        }
    }

    void GenerateTakegushi()
    {
        int x = Random.Range(0, gridSize);
        int z = Random.Range(0, gridSize);
        Vector3 generatePosition = new Vector3(-3.6f + x * spacing, startHeight, -3.6f + z * spacing);
        GameObject takegushi = Instantiate(takegushiPrefab, generatePosition, Quaternion.identity, parentObject);
        StartCoroutine(FallAndRise(takegushi));
    }

    IEnumerator FallAndRise(GameObject takegushi)
    {
        Vector3 startPosition = takegushi.transform.position;
        Vector3 endPosition = startPosition + Vector3.down * dropHeight;

        while (takegushi.transform.position.y > endPosition.y)
        {
            takegushi.transform.position = Vector3.MoveTowards(takegushi.transform.position, endPosition, fallSpeed * Time.deltaTime);
            yield return null;
        }

        yield return new WaitForSeconds(0.3f);

        while (takegushi.transform.position.y < startPosition.y)
        {
            takegushi.transform.position = Vector3.MoveTowards(takegushi.transform.position, startPosition, riseSpeed * Time.deltaTime);
            yield return null;
        }

        Destroy(takegushi);
    }
}

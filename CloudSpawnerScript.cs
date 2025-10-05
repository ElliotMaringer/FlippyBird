using UnityEngine;

public class CloudSpawnerScript : MonoBehaviour
{
    public GameObject cloud;
    public float heightOffset;
    public float distanceOffset;
    public float spawnRate;
    private float timer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnClouds();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnClouds();
            timer = 0;
        }
    }

    void spawnClouds()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        float highestDistance = transform.position.x + distanceOffset;
        float lowestDistance = transform.position.x - distanceOffset; 
        Instantiate(cloud, new Vector3(Random.Range(lowestDistance, highestDistance), Random.Range(lowestPoint, highestPoint), 1), transform.rotation);
        Instantiate(cloud, new Vector3(Random.Range(lowestDistance, highestDistance), Random.Range(lowestPoint, highestPoint), 1), transform.rotation);
    }
}

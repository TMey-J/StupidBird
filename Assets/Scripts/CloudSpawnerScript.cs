using System.Linq;
using UnityEngine;
using static UnityEngine.Audio.ProcessorInstance;

public class CloudSpawnerScript : MonoBehaviour
{
    public GameObject[] clouds;
    public float minY = -12;
    public float maxY = 10;
    public float spawnX = 7;
    private float lastY = 0f;
    public float lastX = 0f;

    public int spawnerRate = 4;
    void Start()
    {
        lastX = transform.position.x;
        CloudSpawner(0);
    }

    // Update is called once per frame
    void Update()
    {
        var clouds = GameObject.FindGameObjectsWithTag("Cloud");
        if (clouds.Length <= spawnerRate)
        {
            lastX = clouds.Last().transform.position.x;
            for (int i = 0; i < spawnerRate; i++)
                CloudSpawner(20);
        }
    }
    void CloudSpawner(float NextCloudDistance)
    {
        lastX = lastX + NextCloudDistance;
        int randomIndex = Random.Range(0, clouds.Length);
        var selectedItem = clouds[randomIndex];
        var randomY = Random.Range(minY, maxY);
        while(true)
        {
            if (randomY > lastY + 4 || randomY < lastY - 4)
                break;
            randomY = Random.Range(minY, maxY);
        }
        lastY = randomY;
        Instantiate(selectedItem, new Vector3(lastX, randomY, 0), Quaternion.identity);
    }
}

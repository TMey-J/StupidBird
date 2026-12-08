using System.Linq;
using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public int spawnerRate = 4;
    public float hightOffset = 8;
    public float lastPipeX = 0;
    public LogicScript logicScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        lastPipeX = transform.position.x;
        PipeSpawner(0);
    }

    // Update is called once per frame
    void Update()
    {
        var pipes = GameObject.FindGameObjectsWithTag("PipeGroup");

        if (pipes.Length<= spawnerRate)
        {
            lastPipeX=pipes.Last().transform.position.x;
            for (int i = 0; i < spawnerRate; i++)
                PipeSpawner(25);
        }
    }
    void PipeSpawner(float NextPipeDistance)
    {


        lastPipeX = lastPipeX + NextPipeDistance;
        float lowestPipePoint = transform.position.y - hightOffset;
        float highestPipePoint = transform.position.y + hightOffset;
        Instantiate(pipe, new Vector3(lastPipeX, Random.Range(lowestPipePoint, highestPipePoint), 0), transform.rotation);

    }
}

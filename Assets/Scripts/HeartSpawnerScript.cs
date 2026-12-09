using System.Linq;
using UnityEngine;
using static UnityEngine.Audio.ProcessorInstance;

public class HeartSpawnerScript : MonoBehaviour
{
    public LogicScript logicScript;
    public GameObject heart;
    public float hightOffset = 7;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        var heartsLenght = GameObject.FindGameObjectsWithTag("Heart").Length;
        if (logicScript.playerHealth < 3 && heartsLenght == 0 && logicScript.score != 0 && logicScript.score % 5 == 0)
        {
            var pipes = GameObject.FindGameObjectsWithTag("PipeGroup").OrderBy(pipe => pipe.transform.position.x).ToArray();
            if (pipes.Length >= 2)
            {
                GameObject secondToLastPipe = pipes[pipes.Length - 2];
                GameObject lastPipe = pipes[pipes.Length - 1];
                var betweenTowLastPipes = (secondToLastPipe.transform.position.x + lastPipe.transform.position.x) / 2;
                float lowestHeartPoint = transform.position.y - hightOffset;
                float highestHeartPoint = transform.position.y + hightOffset;
                Instantiate(heart, new Vector3(betweenTowLastPipes, Random.Range(lowestHeartPoint, highestHeartPoint), 0), transform.rotation);
            }
        }
    }
}

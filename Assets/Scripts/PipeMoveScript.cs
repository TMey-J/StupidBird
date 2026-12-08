using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{

    public float DestroyZone = -32;
    public LogicScript logicScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left* logicScript.pipeMoveSpeed) * Time.deltaTime;
        if (transform.position.x <= DestroyZone)
        {
            Destroy(gameObject);
        }
    }
}

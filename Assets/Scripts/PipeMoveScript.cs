using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{

    public float DestroyZone = -32;
    public float hightOffset = 8;
    public bool goUp = false;
    public LogicScript logicScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * logicScript.pipeMoveSpeed) * Time.deltaTime;
        if (transform.position.y >= hightOffset || !goUp)
        {
            transform.position = transform.position + (Vector3.down * logicScript.pipeMoveSpeed / 2) * Time.deltaTime;
            if (transform.position.y <= -hightOffset)
            {
                goUp = true;
            }
        }
        else
        {
            transform.position = transform.position + (Vector3.up * logicScript.pipeMoveSpeed / 2) * Time.deltaTime;
            if (transform.position.y >= hightOffset)
            {
                goUp = false;
            }
        }
        if (transform.position.x <= DestroyZone)
        {
            Destroy(gameObject);
        }
    }
}

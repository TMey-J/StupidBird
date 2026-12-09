using System.Linq;
using UnityEngine;
using static UnityEngine.Audio.ProcessorInstance;

public class HeartScript : MonoBehaviour
{
    public LogicScript logicScript;
    public float DestroyZone = -32;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * logicScript.pipeMoveSpeed) * Time.deltaTime;
        if (transform.position.x <= DestroyZone)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3)
        {
            logicScript.playerHealth += 1;
            if (UiManagerScript.Instance != null)
            {
                UiManagerScript.Instance.UpdateHeartsUI();
            }
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class CloudScript : MonoBehaviour
{
    public LogicScript logicScript;

    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        // Move the cloud to the left smoothly
        transform.position += logicScript.pipeMoveSpeed* Time.deltaTime * Vector3.left;

        // Check if the cloud is off the left side of the screen
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewportPos.x < -0.2f) // -0.2 gives it a little buffer before destroying
        {
            Destroy(gameObject);
        }
    }
}

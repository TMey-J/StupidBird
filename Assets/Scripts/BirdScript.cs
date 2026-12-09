using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rb;
    public float velocity=14;
    public LogicScript logicScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity=Vector2.up*velocity;
        }
        if(viewportPos.y<0 || viewportPos.y > 1)
        {
            logicScript.GameOver();
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Pipe")
        {
            if (logicScript.playerHealth <= 0)
            {
                logicScript.GameOver();
            }
            else
            {
                var pipes = GameObject.FindGameObjectsWithTag("PipeGroup");
                foreach (var pipe in pipes)
                {
                    pipe.transform.position= new Vector3(pipe.transform.position.x + 7f, pipe.transform.position.y, pipe.transform.position.z);
                    transform.position= new Vector3(transform.position.x, 0,transform.position.z);

                }
                logicScript.playerHealth -= 1;
                if (UiManagerScript.Instance != null)
                {
                    UiManagerScript.Instance.UpdateHeartsUI();
                }
                logicScript.Pause();

            }

        }
    }
}

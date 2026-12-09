using UnityEngine;
using UnityEngine.UI;

public class UiManagerScript : MonoBehaviour
{
    public Image[] heartImages; // Drag your 3 UI heart images here
    public Sprite fullHeartSprite; // Drag your Full Heart sprite here
    public Sprite emptyHeartSprite; // Drag your Empty Heart sprite here
    public LogicScript logicScript;
    public static UiManagerScript Instance;

    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Awake()
    {
        // Set up the Singleton
        Instance = this;
    }
    public void UpdateHeartsUI()
    {
        // Loop through all 3 heart images
        for (int i = 0; i < heartImages.Length; i++)
        {
            // If the heart index is less than currentHealth, show Full. Otherwise, show Empty.
            if (i < logicScript.playerHealth)
            {
                heartImages[i].sprite = fullHeartSprite;
            }
            else
            {
                heartImages[i].sprite = emptyHeartSprite;
            }
        }
    }
}

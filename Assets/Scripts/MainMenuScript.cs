using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    public Text lastScoureText;
    public Text bestScoureText;
    public int bestScoure=0;
    public int lastScoure=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        GetLastScoure();
        GetBestScoure();
    }
    private void OnEnable()
    {
        GetLastScoure();
        GetBestScoure();
    }
    public void Play()
    {
        SceneManager.LoadScene("MainScene");
    }
    public void Exit()
    {
        Application.Quit();
    }
    void GetLastScoure()
    {
        lastScoure= PlayerPrefs.GetInt("LastScoure");
        lastScoureText.text = $"LastScoure: {lastScoure}";
    }
    void GetBestScoure()
    {
        bestScoure = PlayerPrefs.GetInt("BestScoure");
        bestScoureText.text = $"BestScoure: {bestScoure}";
    }
}

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameoverText;
    public GameObject Manual;
    public Text timeText;
    public Text recordText;

    private float surviveTime;
    private bool isGameover;
    private bool isGameStarted = false;
    public bool IsGameStarted => isGameStarted;

    public float SurviveTime => surviveTime;
    public bool IsGameover => isGameover;

    void Start()
    {
        surviveTime = 0;
        isGameover = false;

        if (Manual != null)
        {
            Manual.SetActive(true);
        }
    }

    void Update()
    {
        if (!isGameStarted && Input.anyKeyDown)
        {
            isGameStarted = true;
            if (Manual != null)
            {
                Manual.SetActive(false); 
            }
        }
        if (isGameStarted && !isGameover)
            {
            surviveTime += Time.deltaTime;
            timeText.text = "Time: " + (int)surviveTime;
            }
        else
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("SampleScene");
            }
        }
    }
    

    public void EndGame() {
        isGameover = true;
        gameoverText.SetActive(true);

        float bestTime = PlayerPrefs.GetFloat("BestTime");
        if (surviveTime > bestTime){
            bestTime = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestTime);
        }
        recordText.text = "Best Time: " + (int)bestTime;
    }
}

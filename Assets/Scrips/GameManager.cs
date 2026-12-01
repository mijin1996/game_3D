using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour{
    public GameObject gameOverUI;
    public Text timeText;
    public Text recordText;
    public GameObject jumpButton;
    public BulletSpawner bulletSpawner;
    public SceneChange SceneChange;

    private float surviveTime;
    private bool isGameover;


    void Start(){
        surviveTime = 0f;
        isGameover = false;
    }

    void Update(){
        if(isGameover){
            if(Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(0)){
                SceneManager.LoadScene("mmain");
            }
            return;
        }

        surviveTime += Time.deltaTime;
        timeText.text = "Time: " + (int)surviveTime;
    }

    public void EndGame(){
        isGameover = true;
        gameOverUI.SetActive(true);
        timeText.enabled = false;
        jumpButton.SetActive(false);
        bulletSpawner.enabled = false;
        bulletSpawner.GetComponent<Animator>().Play("IdleNormal");

        float bestTime = PlayerPrefs.GetFloat("BestTime");

        if(surviveTime > bestTime){
            bestTime = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestTime);
        }
        recordText.text = "Best Time: " + (int)bestTime;
   }

}

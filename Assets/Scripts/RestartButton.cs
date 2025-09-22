using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    //Restart the game
    public void Restart()
    {
        //Make the game seem to restart by reloading the scene
        Time.timeScale = 1;
        SceneManager.LoadScene("Minigame");
    }
}

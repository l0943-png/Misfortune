using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SmiercMenu : MonoBehaviour
{

    public Button menu_button, restart_button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menu_button.onClick.AddListener(TaskOnMenu);
        restart_button.onClick.AddListener(TaskOnRestart);
    }

    void TaskOnMenu()
    {
        SceneManager.LoadScene("MNU");
    }

    void TaskOnRestart()
    {
        // cos zeby moc powiedziec by startowa cutscenke nie odpalal
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

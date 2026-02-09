using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{

    [SerializeField] GameObject _victoryPanel;
    [SerializeField] GameObject _defeatPanel;


    public void DisplayVictoryPanel()
    {
        _victoryPanel.SetActive(true);
    }
    public void DisplayDefeatPanel()
    {
        _defeatPanel.SetActive(true);
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        _defeatPanel.SetActive(false);
        _victoryPanel.SetActive(false);
    }

}

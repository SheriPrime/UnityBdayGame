using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void playGame() { Time.timeScale = 1; SceneManager.LoadScene("EnterLobby"); }
    public void quitGame() { SaveController.SaveBeforeTravel(); Application.Quit(); }
}

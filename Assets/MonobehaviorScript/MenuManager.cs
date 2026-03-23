using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartGame()
    {
        GameData.playerScore = 100; // truyền dữ liệu
        SceneManager.LoadScene("GameScene");
    }
}
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameConfig config; // từ Lab 5
    public SaveManager saveManager;

    PlayerData data;

    void Start()
    {
        data = saveManager.LoadGame();

        if (data == null)
        {
            // nếu chưa có save → dùng config mặc định
            data = new PlayerData();
            data.score = 0;
            data.level = 1;

            Debug.Log("New Game");
        }

        Debug.Log("Score: " + data.score);
        Debug.Log("Level: " + data.level);
    }

    public void Save()
    {
        saveManager.SaveGame(data);
    }

    public void IncreaseScore()
    {
        data.score += 10;
        Debug.Log("Score: " + data.score);
    }
}
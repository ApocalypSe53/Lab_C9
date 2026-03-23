using UnityEngine;

public class JsonManager : MonoBehaviour
{
    public void Start()
    {
        // Tạo dữ liệu
        PlayerData data = new PlayerData();
        data.score = 150;
        data.level = 3;

        // Convert → JSON
        string json = JsonUtility.ToJson(data);

        Debug.Log("JSON: " + json);

        // Convert ← JSON
        PlayerData loadedData = JsonUtility.FromJson<PlayerData>(json);

        Debug.Log("Loaded Score: " + loadedData.score);
        Debug.Log("Loaded Level: " + loadedData.level);
    }
}
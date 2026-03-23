using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    string path;

    void Awake()
    {
        path = Application.persistentDataPath + "/save.json";
        Debug.Log("Save path: " + path);
    }

    public void SaveGame(PlayerData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);

        Debug.Log("Game Saved!");
    }

    public PlayerData LoadGame()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("Game Loaded!");
            return data;
        }
        else
        {
            Debug.Log("No save file!");
            return null;
        }
    }
}
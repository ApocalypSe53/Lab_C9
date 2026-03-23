using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Score nhận được: " + GameData.playerScore);
    }
}
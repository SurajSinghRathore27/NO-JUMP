using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject shopUI; // Assign the shop UI in the Inspector

    void Start()
    {
        shopUI.SetActive(false); // Hide the shop at the start of the game
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            shopUI.SetActive(!shopUI.activeSelf);
        }
    }
}
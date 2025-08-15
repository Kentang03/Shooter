using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public GameObject menuPanel;
    public Button startButton;
    public GameManager gameManager;

    void Start()
    {
        menuPanel.SetActive(true);
        startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        gameManager.ConnectToServer();
        menuPanel.SetActive(false);
    }
}

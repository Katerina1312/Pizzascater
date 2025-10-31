using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Refs")]
    public Button startGameButton;
    public Button jumpButton;
    public GameObject gameOverPanel;
    private Player player;

    private void Awake()
    {
        player = FindAnyObjectByType<Player>();
    }
    void Start()
    {
        startGameButton.gameObject.SetActive(true);
        jumpButton.gameObject.SetActive(false);
    }
    public void StartButton()
    {
        startGameButton.gameObject.SetActive(false);
        jumpButton.gameObject.SetActive(true);
        player.hasStartedGame = true;
    }
    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        jumpButton.gameObject.SetActive(false);
    }
    public void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }
}

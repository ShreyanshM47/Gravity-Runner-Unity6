using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [Header("Settings")]
    public float timeLimit = 120f;
    public int cubesToSpawn = 10;
    public GameObject cubePrefab;
    public Transform player;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI countText;
    public RectTransform gravityArrow;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Spawn Zone")]
    public BoxCollider spawnZone;

    private float timeRemaining;
    private int collectedCount = 0;
    private bool isGameActive = true;
    private PlayerMovement playerScript;

    void Start()
    {
        timeRemaining = timeLimit;
        
        if (player != null)
            playerScript = player.GetComponent<PlayerMovement>();

        SpawnCubes();
        UpdateUI();
        
        if(gameOverPanel) gameOverPanel.SetActive(false);
        if(winPanel) winPanel.SetActive(false);
    }

    void Update()
    {
        if (!isGameActive) return;

        HandleTimer();
        UpdateGravityUI();
    }

    private void HandleTimer()
    {
        timeRemaining -= Time.deltaTime;
        UpdateUI();

        if (timeRemaining <= 0)
        {
            EndGame(false);
        }
    }

    private void SpawnCubes()
    {
        if (spawnZone == null || cubePrefab == null) return;
        Bounds bounds = spawnZone.bounds;

        for (int i = 0; i < cubesToSpawn; i++)
        {
            Vector3 randomPoint = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z)
            );

            GameObject cube = Instantiate(cubePrefab, randomPoint, Quaternion.identity);
            cube.GetComponent<CollectibleCube>().manager = this;
        }
    }

    public void CollectCube()
    {
        collectedCount++;
        UpdateUI();

        if (collectedCount >= cubesToSpawn)
        {
            EndGame(true);
        }
    }

    private void UpdateGravityUI()
    {
        if (gravityArrow == null || playerScript == null) return;

        Vector3 gravityDir = playerScript.GetCurrentGravity();
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        float x = Vector3.Dot(gravityDir, camRight);
        float y = Vector3.Dot(gravityDir, Camera.main.transform.up);

        float angle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
        gravityArrow.rotation = Quaternion.Euler(0, 0, angle + 90f);
    }

    private void UpdateUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        if (countText != null)
        {
            countText.text = "Cubes: " + collectedCount + " / " + cubesToSpawn;
        }
    }

    private void EndGame(bool win)
    {
        isGameActive = false;
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (win && winPanel) winPanel.SetActive(true);
        else if (gameOverPanel) gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
    Time.timeScale = 1;
    SceneManager.LoadScene(0); 
    }
}
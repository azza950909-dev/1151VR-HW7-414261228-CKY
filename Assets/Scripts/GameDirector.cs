using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // 若用傳統 UI Text，可改用 using UnityEngine.UI; 並把 TMP_Text 改成 Text

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("遊戲設定")]
    public float gameDuration = 60f;  // 倒數時間（例如 60 秒）

    [Header("UI 元件")]
    public TMP_Text moneyText;        // 顯示所持金錢數
    public TMP_Text timerText;        // 顯示倒數時間
    public GameObject gameOverPanel;  // 時間到顯示的結束畫面（可選）
    public TMP_Text finalMoneyText;   // 結束時顯示的最終金額（可選）

    public int Money { get; private set; }
    public float RemainingTime { get; private set; }
    public bool IsGameOver { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        Money = 0;
        RemainingTime = gameDuration;
        IsGameOver = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    void Update()
    {
        if (IsGameOver) return;

        RemainingTime -= Time.deltaTime;
        if (RemainingTime <= 0f)
        {
            RemainingTime = 0f;
            UpdateTimerUI();
            EndGame();
            return;
        }

        UpdateTimerUI();
    }

    public void AddMoney(int amount)
    {
        if (IsGameOver) return;

        Money += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${Money}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Timer: {Mathf.CeilToInt(RemainingTime)}s";
        }
    }

    private void EndGame()
    {
        IsGameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (finalMoneyText != null)
            finalMoneyText.text = $"Final Money: ${Money}";

        Debug.Log($"時間到！遊戲結束，最終金額：{Money}");
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
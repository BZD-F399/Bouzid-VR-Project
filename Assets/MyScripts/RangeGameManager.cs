using TMPro;
using UnityEngine;

public class RangeGameManager : MonoBehaviour
{
    public static RangeGameManager Instance { get; private set; }

    [Header("Round Settings")]
    [Min(10f)] public float roundLength = 120f;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text accuracyText;
    public TMP_Text ammoText;
    public GameObject resultsPanel;
    public TMP_Text finalScoreText;

    public int Score { get; private set; }
    public int ShotsFired { get; private set; }
    public int TargetsHit { get; private set; }
    public bool IsRoundActive { get; private set; }

    private float timeRemaining;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        StartRound();
    }

    private void Update()
    {
        if (!IsRoundActive)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndRound();
        }

        UpdateUI();
    }

    public void StartRound()
    {
        Score = 0;
        ShotsFired = 0;
        TargetsHit = 0;
        timeRemaining = roundLength;
        IsRoundActive = true;

        if (resultsPanel != null)
            resultsPanel.SetActive(false);

        UpdateUI();
    }

    public void RegisterShot()
    {
        if (!IsRoundActive)
            return;

        ShotsFired++;
        UpdateUI();
    }

    public void RegisterHit(int points)
    {
        if (!IsRoundActive)
            return;

        TargetsHit++;
        Score += points;
        UpdateUI();
    }

    public void SetAmmo(int currentAmmo, int magazineSize)
    {
        if (ammoText != null)
            ammoText.text = "AMMO: " + currentAmmo + " / " + magazineSize;
    }

    private void EndRound()
    {
        IsRoundActive = false;

        if (resultsPanel != null)
            resultsPanel.SetActive(true);

        if (finalScoreText != null)
        {
            finalScoreText.text =
                "ROUND COMPLETE\n" +
                "Score: " + Score + "\n" +
                "Targets hit: " + TargetsHit + "\n" +
                "Shots fired: " + ShotsFired + "\n" +
                "Accuracy: " + GetAccuracy().ToString("0") + "%";
        }

        UpdateUI();
    }

    private float GetAccuracy()
    {
        if (ShotsFired == 0)
            return 0f;

        return (float)TargetsHit / ShotsFired * 100f;
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "SCORE: " + Score;

        if (timerText != null)
            timerText.text = "TIME: " + Mathf.CeilToInt(timeRemaining);

        if (accuracyText != null)
            accuracyText.text = "ACCURACY: " + GetAccuracy().ToString("0") + "%";
    }
}

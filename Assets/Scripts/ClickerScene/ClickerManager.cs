
using UnityEngine.InputSystem;
using UnityEngine;
using System.Numerics;
using TMPro;

public class ClickerManager : MonoBehaviour
{
    [Header("Score")]
    private BigInteger score = BigInteger.Zero;
    private BigInteger scoreMultiplier = BigInteger.One;
    private int upgradeLevel = 0;

    [Header("References")]
    [SerializeField] private ClickerDatabaseManager databaseManager;
    [SerializeField] private ClickUpgradeManager upgradeManager;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text multText;

    private void Start()
    {
        LoadScore();

        UpdateScoreText();
        UpdateMultText();

        upgradeManager.RefreshUpgradeUI();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
        {
            AddTestScore();
        }
    }

    private void LoadScore()
    {
        databaseManager.GetScore(
            out score,
            out scoreMultiplier,
            out upgradeLevel
        );

        Debug.Log("Puntuación cargada: " + score);
        Debug.Log("Multiplicador cargado: x" + scoreMultiplier);
        Debug.Log("Nivel de mejora cargado: " + upgradeLevel);
    }

    public void Click()
    {
        AddScore(BigInteger.One);
    }

    public void AddScore(BigInteger amount)
    {
        score += amount * scoreMultiplier;

        UpdateScoreText();
    }

    public bool TryPurchaseUpgrade(
        BigInteger price,
        BigInteger newMultiplier)
    {
        if (score < price)
        {
            return false;
        }

        score -= price;

        scoreMultiplier *= newMultiplier;

        upgradeLevel++;

        UpdateScoreText();
        UpdateMultText();

        return true;
    }

    private void UpdateScoreText()
    {
        scoreText.text = NumberFormatter.FormatNumber(score);
    }

    private void UpdateMultText()
    {
        multText.text = "x" + NumberFormatter.FormatNumber(scoreMultiplier);
    }

    public void SaveScore()
    {
        databaseManager.SaveScore(
            score,
            scoreMultiplier,
            upgradeLevel
        );

        Debug.Log("Puntuación guardada: " + score);
        Debug.Log("Multiplicador guardado: x" + scoreMultiplier);
        Debug.Log("Nivel guardado: " + upgradeLevel);
    }

    public BigInteger GetScore()
    {
        return score;
    }

    public BigInteger GetScoreMultiplier()
    {
        return scoreMultiplier;
    }

    public int GetUpgradeLevel()
    {
        return upgradeLevel;
    }

    public void AddTestScore()
    {
        BigInteger testAmount = 1000000000;

        score += testAmount;

        UpdateScoreText();

        Debug.Log("Puntos de prueba añadidos: " + testAmount);
    }
}

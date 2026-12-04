
using UnityEngine;
using System.Numerics;
using TMPro;

public class ClickUpgradeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerManager clickerManager;
    [SerializeField] private TMP_Text nextMultiplierText;
    [SerializeField] private TMP_Text upgradePriceText;
    [SerializeField] private UpgradePopup upgradePopup;

    private BigInteger nextMultiplier;
    private BigInteger upgradePrice;

    private void CalculateNextMultiplier()
    {
        int currentLevel = clickerManager.GetUpgradeLevel();

        nextMultiplier =
            UpgradePriceCalculator.GetNextMultiplier(currentLevel);
    }

    private void CalculateUpgradePrice()
    {
        upgradePrice = UpgradePriceCalculator.GetPrice(
            clickerManager.GetScoreMultiplier(),
            clickerManager.GetUpgradeLevel()
        );
    }

    public void RefreshUpgradeUI()
    {
        CalculateNextMultiplier();
        CalculateUpgradePrice();

        nextMultiplierText.text =
            "x" + NumberFormatter.FormatNumber(nextMultiplier);

        upgradePriceText.text =
            NumberFormatter.FormatNumber(upgradePrice);
    }

    public void BuyUpgrade()
    {
        bool purchased = clickerManager.TryPurchaseUpgrade(
            upgradePrice,
            nextMultiplier
        );

        if (purchased)
        {
            upgradePopup.Show("¡MEJORA COMPRADA!");

            RefreshUpgradeUI();
        }
        else
        {
            upgradePopup.Show("¡NO TIENES SUFICIENTES PUNTOS!");
        }
    }
}


using System.Numerics;

public static class UpgradePriceCalculator
{
    public static BigInteger GetNextMultiplier(int upgradeLevel)
    {
        BigInteger multiplier = 2;

        for (int i = 0; i < upgradeLevel; i++)
        {
            if (multiplier == 2)
            {
                multiplier = 5;
            }
            else if (multiplier == 5)
            {
                multiplier = 10;
            }
            else if (multiplier < 100)
            {
                multiplier += 5;
            }
            else
            {
                int digits = multiplier.ToString().Length;

                BigInteger step = 25 * BigInteger.Pow(10, digits - 3);

                multiplier += step;
            }
        }

        return multiplier;
    }

    public static int GetTargetClicks(int upgradeLevel)
    {
        int targetClicks = 15 + (upgradeLevel * 2);

        if (targetClicks > 150)
            targetClicks = 150;

        return targetClicks;
    }

    public static BigInteger GetPrice(
        BigInteger currentMultiplier,
        int upgradeLevel)
    {
        int targetClicks = GetTargetClicks(upgradeLevel);

        return currentMultiplier * targetClicks;
    }
}

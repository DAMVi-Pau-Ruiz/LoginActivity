
using System.Numerics;

public static class NumberFormatter
{
    private static readonly string[] suffixes =
    {
        "", "K", "M", "B", "T",
        "Qa", "Qi", "Sx", "Sp", "Oc",
        "No", "Dc", "Ud", "Dd", "Td",
        "Qad", "Qid", "Sxd", "Spd", "Ocd",
        "Nod", "Vg", "Uvg", "Dvg", "Tvg",
        "Qavg", "Qivg", "Sxvg", "Spvg", "Ocvg",
        "Novg", "Tg", "Utg", "Dtg", "Ttg",
        "Qatg", "Qitg", "Sxtg", "Sptg", "Octg",
        "Notg", "Qag", "Uqag", "Dqag", "Tqag",
        "Qaqag", "Qiqag", "Sxqag", "Spqag", "Ocqag",
        "Noqag"
    };

    public static string FormatNumber(BigInteger number)
    {
        if (number < 1000)
        {
            return number.ToString();
        }

        string numberString = number.ToString();

        int suffixIndex = (numberString.Length - 1) / 3;
        int digitsBeforeDecimal = (numberString.Length - 1) % 3 + 1;

        string wholePart = numberString.Substring(0, digitsBeforeDecimal);

        string decimalPart = "";

        if (digitsBeforeDecimal < numberString.Length)
        {
            decimalPart = numberString.Substring(
                digitsBeforeDecimal,
                1
            );
        }

        if (suffixIndex < suffixes.Length)
        {
            return wholePart +
                   (decimalPart != "" ? "." + decimalPart : "") +
                   suffixes[suffixIndex];
        }

        return wholePart +
               (decimalPart != "" ? "." + decimalPart : "") +
               "e" + (numberString.Length - 1);
    }
}

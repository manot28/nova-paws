using UnityEngine;

public static class NumberFormatting
{
    public static string FormatNumber(long number)
    {
        if (number >= 1000000000)
            return (number / 1000000000D).ToString("0.#") + "B";
        if (number >= 1000000)
            return (number / 1000000D).ToString("0.#") + "M";
        if (number >= 1000)
            return (number / 1000D).ToString("0.#") + "K";

        return number.ToString();
    }

    // Overload if your game uses float/double for currencies
    public static string FormatNumber(double number)
    {
        if (number >= 1000000000)
            return (number / 1000000000D).ToString("0.#") + "B";
        if (number >= 1000000)
            return (number / 1000000D).ToString("0.#") + "M";
        if (number >= 1000)
            return (number / 1000D).ToString("0.#") + "K";

        return number.ToString("0");
    }
}
namespace ShokuPlan.Core;

/// <summary>
/// Baker's math: every ingredient is written as a percentage of the total flour weight.
/// Flour is always 100%. Example: 500 g flour + 10 g salt → salt is 2%.
/// </summary>
public static class BakersMath
{
    /// <summary>
    /// Returns an ingredient's weight as a percentage of the flour weight, rounded to 1 decimal.
    /// </summary>
    /// <param name="ingredientGrams">Weight of the ingredient in grams (0 or more).</param>
    /// <param name="flourGrams">Total flour weight in grams (more than 0).</param>
    public static decimal Percent(decimal ingredientGrams, decimal flourGrams)
    {
        if (flourGrams <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(flourGrams), flourGrams, "Flour weight must be greater than zero.");
        }

        if (ingredientGrams < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ingredientGrams), ingredientGrams, "Ingredient weight can't be negative.");
        }

        return Math.Round(ingredientGrams / flourGrams * 100m, 1, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Hydration = total liquid (water, milk, etc.) as a percentage of flour.
    /// Example: 500 g flour + 340 g milk → 68% hydration.
    /// </summary>
    public static decimal Hydration(decimal liquidGrams, decimal flourGrams) =>
        Percent(liquidGrams, flourGrams);
}

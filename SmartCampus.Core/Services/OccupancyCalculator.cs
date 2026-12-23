using SmartCampus.Core.Enums;

namespace SmartCampus.Core.Services;

/// <summary>
/// Règles de calcul du taux d'occupation (en pourcentage, de 0 à 100).
/// Tout est regroupé ici pour pouvoir ajuster les seuils facilement
/// après validation avec l'encadrant.
/// </summary>
public static class OccupancyCalculator
{
    // Seuils : Faible < 35 %, Modéré < 65 %, Élevé < 90 %, Complet à partir de 90 %.
    public static OccupancyLevel LevelFromRate(double rate) => rate switch
    {
        < 35 => OccupancyLevel.Low,
        < 65 => OccupancyLevel.Moderate,
        < 90 => OccupancyLevel.High,
        _ => OccupancyLevel.Full
    };

    // Quand l'étudiant donne seulement un niveau (sans nombre de personnes),
    // on retient un taux représentatif de ce niveau.
    public static double RateFromLevel(OccupancyLevel level) => level switch
    {
        OccupancyLevel.Low => 20,
        OccupancyLevel.Moderate => 50,
        OccupancyLevel.High => 80,
        OccupancyLevel.Full => 100,
        _ => throw new ArgumentOutOfRangeException(nameof(level), "Niveau inconnu.")
    };

    // Quand on connaît le nombre de personnes, le nombre prime sur le niveau déclaré.
    public static (double Rate, OccupancyLevel Level) FromCount(int count, int capacity)
    {
        var rate = Math.Round(Math.Min(count * 100.0 / capacity, 100), 1);
        return (rate, LevelFromRate(rate));
    }
}

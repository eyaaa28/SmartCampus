using SmartCampus.Core.Enums;

namespace SmartCampus.Web.Services;

/// <summary>Textes français et couleurs affichés dans l'interface.</summary>
public static class UiLabels
{
    public static string TypeLabel(SpaceType type) => type switch
    {
        SpaceType.Classroom => "Salle de cours",
        SpaceType.Library => "Bibliothèque",
        SpaceType.ComputerLab => "Salle informatique",
        SpaceType.StudyRoom => "Salle d'étude",
        SpaceType.CommonArea => "Espace commun",
        _ => type.ToString()
    };

    public static string SpaceStatusLabel(SpaceStatus status) => status switch
    {
        SpaceStatus.Open => "Ouvert",
        SpaceStatus.TemporarilyClosed => "Fermé temporairement",
        SpaceStatus.Unavailable => "Indisponible",
        _ => status.ToString()
    };

    public static string SpaceStatusBadge(SpaceStatus status) => status switch
    {
        SpaceStatus.Open => "bg-success",
        SpaceStatus.TemporarilyClosed => "bg-warning text-dark",
        _ => "bg-secondary"
    };

    public static string LevelLabel(OccupancyLevel level) => level switch
    {
        OccupancyLevel.Low => "Calme",
        OccupancyLevel.Moderate => "Modéré",
        OccupancyLevel.High => "Chargé",
        OccupancyLevel.Full => "Complet",
        _ => "Inconnu"
    };

    public static string LevelBadge(OccupancyLevel level) => level switch
    {
        OccupancyLevel.Low => "bg-success",
        OccupancyLevel.Moderate => "bg-warning text-dark",
        OccupancyLevel.High => "bg-danger",
        OccupancyLevel.Full => "bg-dark",
        _ => "bg-secondary"
    };

    public static string ReportStatusLabel(ReportStatus status) => status switch
    {
        ReportStatus.Pending => "En attente",
        ReportStatus.Accepted => "Accepté",
        ReportStatus.Rejected => "Rejeté",
        _ => status.ToString()
    };

    public static string ReportStatusBadge(ReportStatus status) => status switch
    {
        ReportStatus.Pending => "bg-warning text-dark",
        ReportStatus.Accepted => "bg-success",
        _ => "bg-danger"
    };

    public static string RoleLabel(string? role) => role switch
    {
        "Student" => "Étudiant",
        "CampusManager" => "Responsable de campus",
        "Admin" => "Administrateur",
        _ => role ?? ""
    };

    public static string SourceLabel(RecordSource? source) => source switch
    {
        RecordSource.Manual => "Saisie manuelle",
        RecordSource.ValidatedReport => "Signalement validé",
        RecordSource.Sensor => "Capteur",
        _ => "—"
    };

    public static string DayLabel(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => "Lundi",
        DayOfWeek.Tuesday => "Mardi",
        DayOfWeek.Wednesday => "Mercredi",
        DayOfWeek.Thursday => "Jeudi",
        DayOfWeek.Friday => "Vendredi",
        DayOfWeek.Saturday => "Samedi",
        _ => "Dimanche"
    };
}

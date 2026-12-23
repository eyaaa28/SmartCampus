using System.Net;

namespace SmartCampus.Web.Services;

/// <summary>Erreur renvoyée par l'API (message prêt à afficher à l'utilisateur).</summary>
public class ApiException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}

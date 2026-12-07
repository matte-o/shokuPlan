using System.Reflection;

namespace ShokuPlan.Web.Endpoints;

/// <summary>
/// GET /api/v1/health: a simple "is the app running?" check.
/// Later it will also check the database.
/// </summary>
public static class HealthEndpoints
{
    // An "extension method": lets Program.cs write api.MapHealthEndpoints().
    public static RouteGroupBuilder MapHealthEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/health", () => TypedResults.Ok(new HealthResponse("ok", AppVersion)))
           .WithName("GetHealth");

        return api;
    }

    private static readonly string AppVersion =
        typeof(HealthEndpoints).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "unknown";
}

/// <summary>The JSON the health endpoint returns, e.g. { "status": "ok", "version": "1.0.0" }.</summary>
public record HealthResponse(string Status, string Version);

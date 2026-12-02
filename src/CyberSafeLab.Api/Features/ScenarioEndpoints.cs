using CyberSafeLab.Application.Features.Scenarios;

namespace CyberSafeLab.Api.Features;

public static class ScenarioEndpoints
{
    public static void Map(WebApplication app)
    {
        // Endpoint de demonstração e teste do padrão; NÃO constitui Provide activity.
        app.MapGet("/demo/cenarios", (CreateIncidentScenario useCase) =>
            Results.Json(new { tipos = useCase.SupportedCodes }));

        app.MapGet("/demo/cenarios/{tipo}", (string tipo, CreateIncidentScenario useCase) =>
        {
            var scenario = useCase.Execute(tipo);
            return scenario is null
                ? Results.NotFound(new { erro = "Tipo de cenário desconhecido." })
                : Results.Json(scenario);
        });
    }
}

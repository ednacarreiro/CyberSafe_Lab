using CyberSafeLab.Application.Features.Scenarios;
using CyberSafeLab.Domain.Scenarios;

namespace CyberSafeLab.Infrastructure.Scenarios;

// A seleção fica num ponto central, sem espalhar classes concretas pelos endpoints.
// A fábrica propriamente dita é o método polimórfico ScenarioCreator.CreateScenario().
public sealed class ScenarioCreatorRegistry : IScenarioCreatorRegistry
{
    private static readonly IReadOnlyDictionary<string, ScenarioCreator> Creators =
        new Dictionary<string, ScenarioCreator>(StringComparer.OrdinalIgnoreCase)
        {
            ["phishing"] = new PhishingScenarioCreator(),
            ["acesso_nao_autorizado"] = new UnauthorizedAccessScenarioCreator(),
            ["configuracao_insegura"] = new InsecureConfigurationScenarioCreator()
        };

    public ScenarioCreator? Resolve(string code) => Creators.TryGetValue(code, out var creator) ? creator : null;
    public IReadOnlyCollection<string> SupportedCodes => Creators.Keys.ToArray();
}

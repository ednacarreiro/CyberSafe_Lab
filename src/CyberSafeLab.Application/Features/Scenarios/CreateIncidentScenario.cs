using CyberSafeLab.Domain.Scenarios;

namespace CyberSafeLab.Application.Features.Scenarios;

// Vertical Slice: caso de uso de criação de cenários.
public sealed class CreateIncidentScenario(IScenarioCreatorRegistry registry)
{
    public IncidentScenario? Execute(string? code)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length > 60) return null;
        var creator = registry.Resolve(code.Trim());
        return creator?.CreateScenario(); // Invocação do Factory Method polimórfico.
    }

    public IReadOnlyCollection<string> SupportedCodes => registry.SupportedCodes;
}

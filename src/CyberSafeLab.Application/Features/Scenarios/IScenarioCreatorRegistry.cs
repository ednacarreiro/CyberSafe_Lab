using CyberSafeLab.Domain.Scenarios;

namespace CyberSafeLab.Application.Features.Scenarios;

// Abstração da seleção de criadores, independente da infraestrutura.
public interface IScenarioCreatorRegistry
{
    ScenarioCreator? Resolve(string code);
    IReadOnlyCollection<string> SupportedCodes { get; }
}

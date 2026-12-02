namespace CyberSafeLab.Domain.Scenarios;

// Creator (GoF Factory Method): o método de fábrica é definido na classe base.
public abstract class ScenarioCreator
{
    public abstract IncidentScenario CreateScenario();
}

// ConcreteCreators: cada subclasse decide qual o produto concreto a criar.
public sealed class PhishingScenarioCreator : ScenarioCreator
{
    public override IncidentScenario CreateScenario() => new PhishingScenario();
}

public sealed class UnauthorizedAccessScenarioCreator : ScenarioCreator
{
    public override IncidentScenario CreateScenario() => new UnauthorizedAccessScenario();
}

public sealed class InsecureConfigurationScenarioCreator : ScenarioCreator
{
    public override IncidentScenario CreateScenario() => new InsecureConfigurationScenario();
}

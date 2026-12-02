namespace CyberSafeLab.Domain.Scenarios;

// Produto: definição imutável de um exercício EDUCATIVO e simulado.
public abstract record IncidentScenario(
    string Code,
    string Title,
    string Description,
    string Objective,
    IReadOnlyList<string> RecommendedActions);

public sealed record PhishingScenario() : IncidentScenario(
    "phishing", "Mensagem de phishing",
    "Um colaborador recebeu um e-mail que solicita credenciais num portal desconhecido.",
    "Identificar sinais de fraude e indicar medidas preventivas.",
    ["Confirmar o endereço do remetente", "Evitar abrir ligações suspeitas", "Reportar à equipa de segurança"]);

public sealed record UnauthorizedAccessScenario() : IncidentScenario(
    "acesso_nao_autorizado", "Acesso não autorizado",
    "Foi detetado um início de sessão invulgar numa conta de teste.",
    "Selecionar medidas de contenção e proteção de identidade.",
    ["Revogar sessões suspeitas", "Repor credenciais", "Ativar autenticação multifator"]);

public sealed record InsecureConfigurationScenario() : IncidentScenario(
    "configuracao_insegura", "Configuração insegura",
    "Um serviço de laboratório está acessível com permissões excessivas.",
    "Reconhecer o risco e propor uma configuração mais segura.",
    ["Aplicar menor privilégio", "Rever permissões", "Validar o registo de auditoria"]);

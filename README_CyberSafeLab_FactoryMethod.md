# CyberSafe Lab — Padrão de Criação Factory Method

**Unidade curricular:** Arquitetura e Padrões de Software  
**Atividade:** Introdução aos Padrões de Software e Padrões de Criação — semanas 2 e 3 (23 de novembro a 6 de dezembro de 2026)  
**Tecnologias:** ASP.NET Core 10, C#, Minimal APIs, Docker e Render  
**Organização:** Clean Architecture e Vertical Slices  
**Projeto:** CyberSafe Lab — Simulador de Incidentes de Cibersegurança

## 1. Objetivo do projeto

O **CyberSafe Lab** é um *Activity Provider* académico concebido para integrar a arquitetura **Inven!RA**. O seu domínio corresponde a exercícios educativos simulados de resposta a incidentes de cibersegurança. Disponibiliza os cinco serviços RESTful exigidos para o registo, configuração, instanciação e obtenção de indicadores analíticos da atividade, com dados de demonstração nesta fase.

Na atividade prática das semanas 2 e 3, o objetivo específico é **identificar, implementar e documentar um padrão de criação**. Foi escolhido o **Factory Method**, aplicado à criação de cenários de incidentes simulados. A demonstração do padrão é independente do futuro serviço *Provide activity*, que ainda não foi implementado.

## 2. Problema de desenho identificado

O sistema contempla diferentes tipos de incidentes, cada um com a sua narrativa, objetivo pedagógico e ações recomendadas. Atualmente estão definidos:

| Código | Cenário | Objetivo pedagógico |
|---|---|---|
| `phishing` | Mensagem de phishing | Reconhecer sinais de fraude e indicar medidas preventivas |
| `acesso_nao_autorizado` | Acesso não autorizado | Selecionar medidas de contenção e proteção de identidade |
| `configuracao_insegura` | Configuração insegura | Identificar permissões excessivas e propor medidas corretivas |

Se os endpoints ou casos de uso instanciassem diretamente `PhishingScenario`, `UnauthorizedAccessScenario` ou `InsecureConfigurationScenario`, a lógica de aplicação ficaria dependente das classes concretas. A introdução de novos cenários poderia obrigar a alterar vários pontos do código.

Pretende-se, por isso, **separar o pedido de criação de um cenário da escolha da classe concreta que o representa**.

## 3. Porquê Factory Method?

O *Factory Method*, descrito por Gamma, Helm, Johnson e Vlissides, define um método para criar objetos de um tipo comum e permite às subclasses criadoras decidir que implementação concreta é instanciada.

No CyberSafe Lab, a classe abstrata `ScenarioCreator` declara `CreateScenario()`, que devolve um `IncidentScenario`. Cada criador concreto implementa o método e constrói o cenário correspondente. O caso de uso trabalha com `ScenarioCreator` e `IncidentScenario`, sem necessitar de instanciar diretamente as classes concretas dos cenários.

**A distinção essencial:** `ScenarioCreatorRegistry` apenas **seleciona** o criador apropriado através do código recebido; o *Factory Method* propriamente dito é **`ScenarioCreator.CreateScenario()`**, implementado polimorficamente nos criadores concretos.

### 3.1. Justificação face a outros padrões

- **Abstract Factory:** destina-se à criação de famílias de produtos relacionados; neste caso cria-se um cenário individual.
- **Builder:** seria útil para uma construção complexa e faseada, que não é necessária na implementação atual.
- **Prototype:** pressuporia a clonagem de objetos pré-configurados, em vez de criadores concretos.
- **Singleton:** controla a existência de instâncias, não a variação do tipo de cenário criado.

## 4. Classes envolvidas e papéis no padrão

| Papel no Factory Method | Classe/elemento C# | Responsabilidade |
|---|---|---|
| **Product** | `IncidentScenario` | Contrato abstrato comum para os cenários educativos |
| **ConcreteProduct** | `PhishingScenario` | Representa o incidente simulado de phishing |
| **ConcreteProduct** | `UnauthorizedAccessScenario` | Representa o incidente simulado de acesso não autorizado |
| **ConcreteProduct** | `InsecureConfigurationScenario` | Representa o incidente simulado de configuração insegura |
| **Creator** | `ScenarioCreator` | Declara o método abstrato `CreateScenario()` |
| **ConcreteCreator** | `PhishingScenarioCreator` | Devolve uma instância de `PhishingScenario` |
| **ConcreteCreator** | `UnauthorizedAccessScenarioCreator` | Devolve uma instância de `UnauthorizedAccessScenario` |
| **ConcreteCreator** | `InsecureConfigurationScenarioCreator` | Devolve uma instância de `InsecureConfigurationScenario` |
| **Cliente do padrão** | `CreateIncidentScenario` | Resolve o criador e invoca `CreateScenario()` |
| **Contrato auxiliar** | `IScenarioCreatorRegistry` | Define como obter um criador e listar os tipos disponíveis |
| **Implementação auxiliar** | `ScenarioCreatorRegistry` | Associa códigos de cenário aos criadores concretos |
| **Entrada HTTP** | `ScenarioEndpoints` | Expõe endpoints de demonstração; não decide qual classe concreta instanciar |

### 4.1. Localização no código

```text
src/
├── CyberSafeLab.Domain/
│   └── Scenarios/
│       ├── IncidentScenario.cs       # Product e ConcreteProducts
│       └── ScenarioCreator.cs        # Creator e ConcreteCreators
├── CyberSafeLab.Application/
│   └── Features/Scenarios/
│       ├── IScenarioCreatorRegistry.cs
│       └── CreateIncidentScenario.cs
├── CyberSafeLab.Infrastructure/
│   └── Scenarios/
│       └── ScenarioCreatorRegistry.cs
└── CyberSafeLab.Api/
    ├── Features/ScenarioEndpoints.cs
    └── Program.cs                    # Registo no contentor de DI
```

## 5. Funcionamento da implementação

1. O cliente invoca `GET /demo/cenarios/{tipo}`, por exemplo `/demo/cenarios/phishing`.
2. `ScenarioEndpoints` chama o caso de uso `CreateIncidentScenario.Execute(tipo)`.
3. O caso de uso valida o código e pede um criador a `IScenarioCreatorRegistry.Resolve(tipo)`.
4. A implementação `ScenarioCreatorRegistry` devolve o criador adequado, por exemplo `PhishingScenarioCreator`.
5. O caso de uso invoca `creator.CreateScenario()` **através da abstração `ScenarioCreator`**.
6. O criador concreto instancia `PhishingScenario` e devolve-o como `IncidentScenario`.
7. O endpoint devolve o cenário em JSON. Para um código desconhecido, devolve **HTTP 404**.

Exemplo do método de fábrica:

```csharp
public abstract class ScenarioCreator
{
    public abstract IncidentScenario CreateScenario();
}

public sealed class PhishingScenarioCreator : ScenarioCreator
{
    public override IncidentScenario CreateScenario() => new PhishingScenario();
}
```

Este excerto corresponde à implementação em `CyberSafeLab.Domain/Scenarios/ScenarioCreator.cs`.

## 6. Integração na arquitetura do projeto

A organização segue a separação de responsabilidades prevista para **Clean Architecture**, com casos de uso orientados por **Vertical Slices**:

- **Domain:** produtos e criadores do Factory Method, sem referências a HTTP ou ao Render.
- **Application:** caso de uso `CreateIncidentScenario` e interface `IScenarioCreatorRegistry`.
- **Infrastructure:** seleção e registo dos criadores concretos, através de `ScenarioCreatorRegistry`.
- **Api:** endpoints HTTP e configuração de injeção de dependências em `Program.cs`.

Em `Program.cs`, o registo do mecanismo auxiliar é:

```csharp
builder.Services.AddSingleton<IScenarioCreatorRegistry, ScenarioCreatorRegistry>();
builder.Services.AddTransient<CreateIncidentScenario>();
```

**Nota:** o ciclo de vida *Singleton* atribuído ao registo no contentor de dependências do ASP.NET Core não altera a identificação do padrão de criação objeto de estudo: o padrão implementado e documentado é o **Factory Method**.

## 7. Diagramas da implementação

A documentação inclui os dois diagramas centrados no padrão:

1. **Diagrama de componentes — Factory Method:** mostra `CreateIncidentScenario`, `IScenarioCreatorRegistry`, `ScenarioCreatorRegistry`, `ScenarioCreator` e os produtos/criadores concretos, bem como as relações de dependência e criação.
2. **Diagrama de sequência — Factory Method:** representa o percurso do pedido HTTP até à invocação polimórfica de `CreateScenario()` e à devolução do produto concreto.

Ficheiros disponibilizados para edição no **draw.io**:

- `CyberSafeLab_Componentes_FactoryMethod.drawio`
- `CyberSafeLab_Sequencia_FactoryMethod.drawio`
- `CyberSafeLab_Diagramas_FactoryMethod.drawio` (ambos na mesma estrutura)

Estes ficheiros draw.io foram disponibilizados separadamente do projeto original. No arquivo do código existem ainda representações dos diagramas na pasta `docs/`, incluindo ficheiros `.puml` e `.png`.

O diagrama de acesso do aluno ao LMS/Inven!RA, pedido pelo docente na revisão arquitetural, está documentado em `docs/Sequencia_Acesso_Aluno_InvenIRA.md`. É **distinto dos dois diagramas exigidos para o Factory Method**.

## 8. Serviços Inven!RA e limites desta fase

Os cinco serviços exigidos pela especificação mantêm-se separados dos endpoints de demonstração:

| Campo de registo | Método HTTP | Endpoint |
|---|---|---|
| `config_url` | GET | `/configuracao-atividade.html` |
| `json_params_url` | GET | `/json-params-atividade` |
| `user_url` | POST | `/deploy-atividade` |
| `analytics_list_url` | GET | `/lista-analytics-atividade` |
| `analytics_url` | POST | `/analytics-atividade` |

O registo é apresentado em `GET /registo-atividade`. Os endpoints `GET /demo/cenarios` e `GET /demo/cenarios/{tipo}` **servem apenas para demonstrar e testar o Factory Method**; não são endpoints do contrato Inven!RA.

A documentação Inven!RA prevê que o LMS forneça o identificador do utilizador à plataforma, que o substitui por um identificador interno antes de contactar o Activity Provider. O CyberSafe Lab não deve receber o identificador original do LMS. Esta separação está documentada, mas **o fluxo completo de acesso do aluno ainda não foi implementado nesta fase**.

**Limitações atuais:** analytics fictícios, sem persistência de resultados reais por aluno/instância; serviço *Provide activity* ainda não implementado. Não se afirma que exista uma integração completa LMS → Inven!RA → CyberSafe Lab validada em produção.

## 9. Compilar, executar e testar

Na pasta raiz do projeto, no PowerShell do Windows:

```powershell
dotnet --version
dotnet restore .\src\CyberSafeLab.Api\CyberSafeLab.Api.csproj
dotnet build .\src\CyberSafeLab.Api\CyberSafeLab.Api.csproj
$env:PORT = "3000"
dotnet run --project .\src\CyberSafeLab.Api\CyberSafeLab.Api.csproj --no-launch-profile
```

Manter o servidor em execução e, **num segundo terminal**, testar:

```powershell
.\tests\Testar-Servicos.ps1
```

Os testes incluem a resposta dos serviços REST, o catálogo dos três criadores, os três cenários e o comportamento HTTP 404 para cenários desconhecidos. Na validação local comunicada durante o desenvolvimento, **todos os testes HTTP passaram**.

Para testar a versão publicada no Render:

```powershell
.\tests\Testar-Servicos.ps1 -BaseUrl "https://cybersafe-lab-invenira.onrender.com"
```

Endereço de registo: <https://cybersafe-lab-invenira.onrender.com/registo-atividade>. A publicação/atualização no Render foi confirmada durante o desenvolvimento; a execução dos testes neste URL deverá ser repetida após qualquer alteração de código.

## 10. Benefícios e consequências do padrão

**Benefícios:**

- O caso de uso recebe produtos através da abstração `IncidentScenario` e não instancia cenários concretos.
- O método de criação concentra-se em criadores específicos e pode ser testado isoladamente.
- A adição de um cenário pode preservar o caso de uso e o endpoint já existentes.
- A lógica de criação permanece separada dos contratos REST da Inven!RA.

**Compromissos e limitações:**

- A solução requer várias classes, um criador por cenário e um mecanismo de seleção.
- A disponibilização de um novo tipo exige acrescentar e registar o respetivo criador; poderá também exigir atualização da configuração exposta ao docente.
- O Factory Method não assegura, por si só, persistência de dados, autenticação, controlo de acessos ou auditoria.
- A utilização do padrão deve ser avaliada face à necessidade real de variantes: para um único cenário fixo, a instanciação direta seria mais simples.

## 11. Referências

- Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1995). *Design Patterns: Elements of Reusable Object-Oriented Software*. Addison-Wesley.
- Morgado, L., & Cassola, F. (2022). *Activity Providers na Inven!RA*. Universidade Aberta.
- Morgado, L., et al. (2023). *Inven!RA Architecture for Sustainable Deployment of Immersive Learning Environments*. *Sustainability, 15*(1), 857. https://doi.org/10.3390/su15010857
- Universidade Aberta (2026). *Atividade prática — usar padrões de criação no projeto*. Unidade curricular Arquitetura e Padrões de Software.

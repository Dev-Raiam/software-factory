# ADR-0001: Implementar os mecanismos técnicos próprios em Infra

- **Status**: Proposto
- **Data**: 18/12/2026
- **Decisores**: mantenedores do serviço
- **Relacionado**: Princípios II, III, V, VI, VIII e IX da constituição; job `factory/002-implementar-os-mecanismos-t` (issue #8)

## Contexto e problema

A base do serviço (issue #7) tem o host, o tratador único de exceções e os health checks, mas nenhuma feature. Antes
da primeira feature, cada caso de uso precisa de um caminho único para receber a requisição, validá-la, chegar ao
handler e devolver o status HTTP certo. A constituição exige que esses mecanismos existam uma única vez em
`src/Infra/` (Princípio II), proíbe mediator de terceiros e FluentValidation, exige versionamento por segmento de URL,
contrato publicado em OpenAPI com nomes de schema estáveis (Princípio V), leitura de `$type` só por lista fechada
(Princípio VI) e listagens paginadas (Princípio IX). Sem uma convenção registrada, cada feature tenderia a resolver
isso do seu jeito.

## Fatores de decisão

- Um só mecanismo, reutilizado por todas as features, sem pacote de mediator nem de validação de terceiros.
- Handlers registrados por varredura do assembly, sem registro manual.
- Respostas e erros com formato previsível: `ProblemDetails` e `ValidationProblemDetails`, chaves de erro em
  camelCase e mensagens em português.
- Nomes de schema OpenAPI derivados da estrutura da feature, para que o contrato não mude por acidente.
- Nenhum tipo arbitrário instanciado a partir de `$type`.
- O mínimo de pacotes externos, cada um justificado.

## Opções consideradas

1. Mediator, resultados, validação, JSON e paginação próprios em `src/Infra/`; versionamento com `Asp.Versioning.*`;
   OpenAPI com o gerador nativo `Microsoft.AspNetCore.OpenApi`, integrado ao versionamento por
   `Asp.Versioning.OpenApi`.
2. MediatR e FluentValidation: rejeitado pela constituição (Princípio II) e desnecessário para um despacho por tipo.
3. Swashbuckle para o OpenAPI: rejeitado. O ASP.NET Core 10 já gera o documento com `Microsoft.AspNetCore.OpenApi`,
   pacote do próprio .NET, mantido junto com o runtime; o Swashbuckle duplicaria o gerador e traria a interface
   Swagger, que o serviço não publica.
4. Versionamento feito à mão (prefixo fixo na rota): rejeitado. O ASP.NET Core não tem versionamento de API
   embutido; reimplementar a leitura da versão, a restrição de rota `apiVersion`, os grupos do API Explorer e a
   substituição da versão na URL seria um mecanismo próprio maior que o pacote.
5. `AddOpenApi("v1")` do .NET sem `Asp.Versioning.OpenApi`: rejeitado. Os analisadores do `Asp.Versioning` 10
   (AV0029 e AV0030) acusam o registro como redundante e o mapeamento sem documento por versão; com
   `TreatWarningsAsErrors` o build quebra, e suprimir avisos é desvio (Princípio IX).

## Decisão

- **Mediator** (`src/Infra/Mediator/`): `Command` (com `Validate()` sem parâmetros), `Query`, `QueryFilter`,
  `ICommandHandler<T>`, `IQueryHandler<T>` (método único `Handle(request, cancellationToken)`), `CommandHandler` e
  `QueryHandler` (com `AddError`, `HasErrors` e `BadRequestFromErrors()`), `IMediator` e o controller base
  `MediatorController`. `AddMediator(assembly)` registra o despachante e todo handler não abstrato do assembly,
  público ou não, aninhado ou não, com tempo de vida scoped.
- **Resultados** (`src/Infra/Results/`): o handler devolve `ResponseResult` (`Ok`, `Created`, `NoContent`,
  `BadRequest`, `NotFound`, `Conflict`), convertido para 200, 201 com `Location`, 204, 400 `ValidationProblemDetails`,
  404 e 409 `ProblemDetails`, sempre `application/problem+json` nos erros. As chaves de erro são convertidas para
  camelCase (`Endereco.Rua` vira `endereco.rua`).
- **Validação na fronteira**: binding e DataAnnotations primeiro, depois `Command.Validate()`, antes do despacho. Toda
  falha, inclusive JSON malformado, responde 400 no mesmo formato. As mensagens de binding são em português; a
  exigência implícita de tipos de referência não anuláveis é desligada, para que todo campo obrigatório declare
  `[Required]` com mensagem em português.
- **Versionamento** (`src/Infra/Versioning/`): segmento de URL, versão padrão 1.0, grupo `'v'VVV` (`v1`) e versão
  substituída na URL. Controllers usam `[ApiVersion("1.0")]` e `[Route("v{version:apiVersion}/...")]`.
- **OpenAPI** (`src/Infra/OpenApi/`, `src/Setup/OpenApiConfig.cs`): um documento por versão, servido em
  `/openapi/v1.json` sem autenticação. Uma regra única, aplicada a todo documento, nomeia os schemas pelo segmento
  `Features` do namespace: `Request.<Feature>[.<Sub>].<Tipo>` para `Command` e `Query`,
  `Response.<Feature>[.<Sub>].<Tipo>` para o namespace `.Response`; o resto mantém o nome padrão. O `[Description]` do
  endpoint vira a descrição da operação.
- **JSON** (`src/Infra/Json/`): `ServiceJsonOptions` é a fonte única de `JsonSerializerOptions` (`System.Text.Json`,
  padrão Web), aplicada ao MVC, ao JSON do ASP.NET Core e, no futuro, às colunas JSON. `$type` só é lido para os
  tipos base da lista fechada `JsonTypeAllowList` (base, derivado, discriminador); discriminador fora da lista ou nome
  de tipo CLR lança `JsonException`, e polimorfismo declarado por atributo fora da lista é desligado. A lista do
  serviço começa vazia.
- **Paginação**: `QueryFilter` recebe `pagina` (padrão 1) e `tamanhoPagina` (padrão 20), ambos no mínimo 1 (abaixo
  disso, 400). O handler usa `Take()`, limitado a 100, e `Skip()`.
- **Pacotes**: `Asp.Versioning.Mvc`, `Asp.Versioning.Mvc.ApiExplorer` e `Asp.Versioning.OpenApi` 10.2 e
  `Microsoft.AspNetCore.OpenApi` 10.0.

## Consequências

### Positivas

- Toda feature segue o mesmo caminho: controller fino, um handler aninhado por caso de uso, resultado tipado.
- Os status, o formato de erro e os nomes de schema saem de um lugar só e são cobertos por teste.
- Nenhuma leitura polimórfica instancia tipo fora da lista fechada.

### Negativas

- O despacho resolve o handler por reflexão (um delegate por tipo de requisição, criado uma vez e guardado).
- Registrar na lista de `$type` um tipo de `Domain/` contraria a regra "Infra não conhece o domínio" fora de
  `Infra/Data/`; isso pede uma decisão quando aparecer a primeira coluna JSON polimórfica (#10/#12).
- `Asp.Versioning.OpenApi` é um pacote a mais, além dos dois de versionamento, exigido pela integração com o
  gerador nativo.

## Verificação

- `tests/Irrigacao.Infra.Tests`: varredura de handlers, conversão de `ResponseResult`, chaves de `AddError`,
  paginação, lista de `$type` e regra de nomes de schema.
- `tests/Irrigacao.Integracao.Tests`: a feature de exemplo, só do projeto de teste, prova o caminho completo (validação,
  201 com `Location`, 409, paginação e documento OpenAPI).
- `tests/Irrigacao.Arquitetura.Tests`: classes agregadoras de handlers e modelos de resposta fora de `Response/`
  quebram o build.

## Referências

- `docs/constituicao.md`, Princípios II, III, V, VI, VIII e IX.
- Spec do job `factory/002-implementar-os-mecanismos-t` (issue #8).
- `src/Infra/Mediator/`, `src/Infra/Results/`, `src/Infra/Json/`, `src/Infra/OpenApi/`, `src/Infra/Versioning/`,
  `src/Setup/OpenApiConfig.cs`.

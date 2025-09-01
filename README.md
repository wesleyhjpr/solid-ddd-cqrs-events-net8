# SOLID + DDD + CQRS + Domain Events (ASP.NET Core .NET 8)

Exemplo completo aplicando SOLID, DDD, CQRS e Domain Events em .NET 8, com contextos delimitados (Catalog e Ordering), persistência com EF Core + SQLite, Outbox Pattern e Minimal APIs.

## Visão geral
- Bounded Contexts:
  - Catalog: gerenciamento de produtos (CRUD + paginação/filtros).
  - Ordering: criação e consulta de pedidos.
- Camadas por contexto: Domain, Application, Infrastructure.
- BuildingBlocks: tipos reutilizáveis (Entity/AggregateRoot, Result, Validation/Notifications, Outbox).
- APIs mínimas com MediatR para comandos/consultas e publicação de Domain Events.
- Outbox Pattern para integração assíncrona via tabela Outbox e hosted service.

## Estrutura das soluções/projetos
- `BuildingBlocks`
  - `Domain`: `Entity`, `AggregateRoot`, `IDomainEvent`.
  - `Results`: `Result`, `Result<T>` e `PagedResult<T>`.
  - `Validation`: `Notifiable`, `Notification`, `IValidator<T>`.
  - `Messaging`: `OutboxMessage` (contrato da Outbox).
- `Catalog.Domain`: Agregado `Product` e Domain Events (ex.: `ProductCreatedDomainEvent`).
- `Catalog.Application`: Commands/Queries/Handlers, validadores e contratos de repositório.
- `Catalog.Infrastructure`: `CatalogDbContext` (EF Core), repositórios EF, Outbox.
- `Ordering.Domain`: Agregado `Order`/`OrderItem` e Domain Events (ex.: `OrderCreatedDomainEvent`).
- `Ordering.Application`: Commands/Queries/Handlers e validadores.
- `Ordering.Infrastructure`: `OrderingDbContext` (EF Core), repositórios EF, Outbox.
- `Api`: Minimal API, DI, Swagger, hosted service `OutboxProcessor` e seed.

## Padrões e decisões
- SOLID
  - Responsabilidade Única: cada classe/handler faz uma coisa bem definida.
  - Aberto/Fechado: diferentes handlers/validadores adicionados sem modificar existentes.
  - Inversão de Dependência: Application depende de abstrações (repositórios, validadores) injetadas.
- DDD
  - Agregados: `Product`, `Order` encapsulam invariantes e expõem comportamentos.
  - Entidades base: `Entity`, `AggregateRoot` gerenciam `Id`, timestamps e `DomainEvents`.
  - Domain Events: registrados no agregado quando algo relevante acontece.
- CQRS
  - Commands (`CreateProduct`, `UpdateProduct`, `DeleteProduct`, `CreateOrder`) separados de Queries (listar/buscar).
  - MediatR orquestra a comunicação entre endpoints e handlers.
- Domain Events + Outbox Pattern
  - Eventos de domínio são capturados no `SaveChangesAsync` do DbContext e serializados em `OutboxMessage`.
  - Tabelas Outbox por contexto: `OutboxMessages` (Catalog) e `OutboxMessages_Ordering` (Ordering).
  - `OutboxProcessor` (HostedService) lê itens não processados e simula publicação/integração, marcando como processados.
- Validação (Notification Pattern)
  - `Notifiable` agrega `Notification`s; agregados/validadores populam erros sem lançar exceções em fluxo normal.
- Result Pattern
  - Handlers retornam `Result`/`Result<T>`, padronizando sucesso/erros para os endpoints HTTP.
- Persistência
  - EF Core + SQLite; DbContext por bounded context; repositórios EF na Infrastructure.
  - Migrations por contexto e histórico separado: `__EFMigrationsHistory_Catalog` e `__EFMigrationsHistory_Ordering`.

## Banco de dados e migrações
- O app chama `Database.Migrate()` no startup para aplicar migrations automaticamente.
- Arquivo SQLite: `Api/bin/Debug/net8.0/app.db` (em execução local).
- Tabelas principais:
  - Catalog: `Products`, `OutboxMessages`.
  - Ordering: `Orders`, `OrderItem`, `OutboxMessages_Ordering`.

## Executando
Pré-requisitos: .NET SDK 8.0+

1) Restaurar ferramentas (se necessário para EF):
- PowerShell (Windows):
  - dotnet tool restore

2) Build e run:
- PowerShell (Windows):
  - dotnet run --project .\Api\Api.csproj

3) Swagger/UI: ver a URL exibida no console (ex.: http://localhost:xxxx/swagger).

Seed de dados:
- Na primeira execução, se o banco estiver vazio, são criados produtos de exemplo e 2 pedidos de exemplo.

## Endpoints principais (resumo)
- Catalog
  - POST `/catalog/products` (cria produto)
    - body: { "name": string, "price": number }
  - PUT `/catalog/products/{id}` (atualiza produto)
    - body: { "id": guid, "name": string, "price": number }
  - DELETE `/catalog/products/{id}`
  - GET `/catalog/products/{id}`
  - GET `/catalog/products?page={page}&size={size}&search={q}&minPrice={m}&maxPrice={M}`
- Ordering
  - POST `/ordering/orders` (cria pedido)
    - body: { "customerId": guid, "items": [{ "productId": guid, "quantity": int, "unitPrice": number }] }
  - GET `/ordering/orders/{id}`
  - GET `/ordering/orders`

As respostas de erro de validação retornam `ValidationProblem` no padrão RFC 7807.

## Como funciona o Outbox Processor
- A cada `SaveChangesAsync`, os `DomainEvents` dos agregados são coletados e inseridos como `OutboxMessage`.
- O `OutboxProcessor` (HostedService) periodicamente lê as tabelas Outbox, simula a publicação (ex.: Console/log) e marca `ProcessedOnUtc`.
- Em produção, substitua a simulação por um publisher real (ex.: Kafka, RabbitMQ, Azure Service Bus).

## Próximos passos (idéias)
- Substituir o publisher fake por um broker real.
- Criar testes unitários e de integração.
- Implementar autorização/autenticação.
- Introduzir leitura otimizada (read models dedicados) e projeções.

## Referências
- SOLID: https://8thlight.com/insights/solid-principles
- DDD (Eric Evans): https://www.domainlanguage.com/ddd/ e https://martinfowler.com/bliki/DomainDrivenDesign.html
- CQRS: https://learn.microsoft.com/azure/architecture/patterns/cqrs e https://martinfowler.com/bliki/CQRS.html
- Domain Events: https://martinfowler.com/eaaDev/DomainEvent.html
- Transactional Outbox: https://microservices.io/patterns/data/transactional-outbox.html
- EF Core: https://learn.microsoft.com/ef/core/
- ASP.NET Core Minimal APIs: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis
- MediatR: https://github.com/jbogard/MediatR

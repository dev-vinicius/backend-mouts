# Developer Evaluation - API de Vendas

Este repositório contém a implementação do desafio backend. As instruções originais do desafio foram preservadas em [README-original.md](README-original.md).

## Visão Geral

O projeto implementa uma API de gerenciamento de vendas usando .NET 8, separação em camadas orientada a DDD, organização de casos de uso com MediatR, EF Core com PostgreSQL, repositórios opcionais com MongoDB, cache com Redis, autenticação JWT, autorização por perfil e testes automatizados.

## Escopo Implementado

- Agregado de vendas com itens, regras de desconto, regras de cancelamento, validação e eventos de domínio.
- Fluxos de criação, autenticação, consulta e exclusão de usuários.
- API REST com paginação, filtros, ordenação, respostas padronizadas e suporte a JWT no Swagger.
- Persistência PostgreSQL com mapeamentos EF Core, migrations, execução automática de migrations e Unit of Work.
- Repositórios MongoDB para vendas e usuários, configuráveis via `appsettings.json`.
- Cache Redis para consultas de vendas usando chaves versionadas e invalidação em operações de escrita.
- Projetos de testes unitários, de integração e funcionais.
- Docker Compose para API, PostgreSQL, MongoDB e Redis.

## Arquitetura

- `Domain`: entidades, enums, validadores, eventos de domínio e contratos de repositório.
- `Application`: commands/queries com MediatR, handlers, DTOs, perfis AutoMapper, abstrações de cache e handlers de eventos.
- `ORM`: contexto e mapeamentos EF Core, repositórios PostgreSQL, repositórios MongoDB, serviço Redis e Unit of Work.
- `WebApi`: controllers, contratos de request/response, autenticação, autorização, Swagger, middleware e extensões de inicialização.
- `IoC`: registro de injeção de dependência para aplicação, infraestrutura, persistência, cache e segurança.

Essa estrutura mantém as regras de negócio nas camadas `Domain` e `Application`, deixando detalhes de infraestrutura atrás de abstrações.

## Regras de Negócio

Os itens da venda aplicam a política de desconto exigida:

- Menos de 4 itens iguais: sem desconto.
- De 4 a 9 itens iguais: 10% de desconto.
- De 10 a 20 itens iguais: 20% de desconto.
- Mais de 20 itens iguais: rejeitado pela validação.

As vendas armazenam snapshots denormalizados de cliente, filial e produto. Isso preserva o histórico da venda mesmo que os dados externos de catálogo, cliente ou filial mudem depois.

## API e Segurança

Endpoints públicos:

- `POST /api/users`
- `POST /api/auth`

Endpoints autenticados:

- `GET /api/users/{id}`
- `DELETE /api/users/{id}`
- `POST /api/sales`
- `GET /api/sales`
- `GET /api/sales/{id}`
- `PUT /api/sales/{id}`
- `PATCH /api/sales/{id}/cancel`
- `PATCH /api/sales/{saleId}/items/{itemId}/cancel`

Somente `Admin` ou `Manager`:

- `DELETE /api/sales/{id}`

O Swagger está configurado com autenticação Bearer. Após autenticar, basta informar o JWT na opção `Authorize`.

## Persistência e Cache

PostgreSQL é o banco relacional principal e usa migrations do EF Core. Ao iniciar, a API verifica se existem migrations pendentes e aplica apenas as que ainda não foram executadas.

MongoDB também foi implementado para usuários e vendas, demonstrando suporte a persistência não relacional. Os nomes das collections ficam no `appsettings.json` por serem configurações não sensíveis.

Redis é usado para cache das consultas de vendas. As chaves incluem os parâmetros da consulta e o valor `sales:version`. Operações de escrita incrementam essa versão, invalidando resultados antigos sem precisar remover cada chave manualmente.

## Configuração

Valores sensíveis são carregados pelo `.env` e não devem ser commitados:

- Senhas dos bancos.
- Connection string do PostgreSQL.
- Connection string do MongoDB.
- Connection string do Redis.
- Chave secreta do JWT.

Valores não sensíveis ficam no `appsettings.json`:

- Provedor de banco selecionado.
- Nome do banco e das collections do MongoDB.
- Flag de cache Redis e TTL.
- Issuer, audience e expiração do JWT.

Para a avaliação, crie um arquivo `.env` no mesmo nível do arquivo do docker compose com o seguinte conteúdo:
```
POSTGRES_PASSWORD=ev@luAt10n
POSTGRES_CONNECTION_STRING=Host=ambev.developerevaluation.database;Port=5432;Database=developer_evaluation;Username=developer;Password=ev@luAt10n

MONGO_ROOT_PASSWORD=ev@luAt10n
MONGO_CONNECTION_STRING=mongodb://developer:ev%40luAt10n@ambev.developerevaluation.nosql:27017

REDIS_PASSWORD=ev@luAt10n
REDIS_CONNECTION_STRING=ambev.developerevaluation.cache:6379,password=ev@luAt10n,abortConnect=false

JWT_SECRET_KEY=jJpaas+rtckRuEUVoccqQ1mRrB6Mm6kyxmz/DKTyoO1wApdZdf2qGjbT+PML1PgxzH49ti1P91rjhZ502brs2A==
```

Normalmente colocaria esses valores no Azure Key Vault junto com as demais configurações no appsettings.json.

## Executar com Docker

```powershell
cd template/backend
docker compose up --build
```

URLs úteis:

- Swagger: `http://localhost:8080/swagger`
- Health check: `http://localhost:8080/health`

## Testes

Executar todos os testes:

```powershell
cd template/backend
dotnet test Ambev.DeveloperEvaluation.sln --no-restore
```

Executar por nível:

```powershell
dotnet test tests/Ambev.DeveloperEvaluation.Unit/Ambev.DeveloperEvaluation.Unit.csproj --no-restore
dotnet test tests/Ambev.DeveloperEvaluation.Integration/Ambev.DeveloperEvaluation.Integration.csproj --no-restore
dotnet test tests/Ambev.DeveloperEvaluation.Functional/Ambev.DeveloperEvaluation.Functional.csproj --no-restore
```

A cobertura de testes inclui:

- Comportamento e validação das entidades de domínio.
- Handlers da aplicação com dependências mockadas.
- Perfis AutoMapper.
- Repositórios PostgreSQL.
- Repositórios MongoDB.
- Serviço de cache Redis.
- Comportamento funcional da API usando `WebApplicationFactory`.

Os testes de integração esperam que os serviços Docker, ou serviços locais equivalentes, estejam disponíveis.

## Observações para Avaliação

- Os eventos atualmente registram mensagens via `ILogger` por meio de handlers na camada de aplicação, mantendo o domínio independente da infraestrutura.
- O Unit of Work centraliza `SaveChangesAsync` e o controle transacional dos comandos com EF Core.
- O arquivo `.env` real é ignorado pelo Git intencionalmente.
- Pode aparecer um warning NuGet para `AutoMapper 13.0.1`; a versão foi mantida porque versões mais novas exigem licença paga.
- Como próximas melhorias de segurança: 
    - Inativaria o cadastro do usuário após X tentativas de login malsucedidas.
    - Adicionaria rate limiting para reduzir tentativas em massa e abuso da API.
    - Configuraria cabeçalhos de segurança como `strict-transport-security`, `x-content-type-options` e `x-frame-options` na hospedagem.
    - Avaliaria substituir o AutoMapper ou implementar mapeamentos próprios com extension methods.
    - Em um cenário real, eu não deixaria `CreateUserCommand` receber `Role` diretamente em uma rota pública. Criaria uma rota protegida para promover usuários comuns a perfis administrativos.

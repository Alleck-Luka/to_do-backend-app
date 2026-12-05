# Todo API

## Descrição da solução

A Todo API é uma aplicação REST desenvolvida em ASP.NET Core para gerenciamento de tarefas (Todo).  
A aplicação permite realizar operações de criação, consulta, atualização e remoção de tarefas, utilizando persistência de dados com Entity Framework Core e SQLite.  
Cada tarefa possui um status que representa seu progresso:

**Pending:** tarefa pendente.  
**InProgress:** tarefa em andamento.  
**Completed:** tarefa concluída.

A solução também conta com documentação interativa dos endpoints por meio do Swagger e testes automatizados para verificar o comportamento da API.

## Tecnologias utilizadas

**.NET 11** - Plataforma de desenvolvimento.  
**ASP.NET** Core Web API - Construção da API REST.  
**C#** - Linguagem de programação.  
**Entity Framework Core** - ORM para acesso e manipulação dos dados.  
**SQLite** - Banco de dados relacional.  
**EF Core Migrations** - Controle de evolução do esquema do banco de dados.  
**Swagger / OpenAPI** - Documentação e exploração dos endpoints.  
**xUnit** - Framework de testes automatizados.  
**Microsoft.AspNetCore.Mvc.Testing** - Infraestrutura para testes de integração da aplicação.

## Como executar o projeto

**Pré-requisitos:**

.NET SDK 11.  
Git.

### Passos:

#### 1. Clonar o repositório

```
git clone https://github.com/Alleck-Luka/to_do-backend-app.git
cd to_do-backend-app
```

#### 2. Restaurar as dependências

```
dotnet restore
```

#### 3. Aplicar as migrations

```
dotnet ef database update --project src/desafio-tecnico-todo --startup-project src/desafio-tecnico-todo
```

#### 4. Executar a aplicação

```
dotnet run --project src/desafio-tecnico-todo
```

#### 5. Acessar a documentação

Com a aplicação em execução, acesse:

```
http://localhost:<PORTA>/swagger
```

A porta pode ser consultada na saída do terminal após iniciar a aplicação.

## Executar os testes

Para executar os testes automatizados:

```
dotnet test
```

Os testes de integração utilizam **WebApplicationFactory** para inicializar a aplicação e SQLite em memória para isolar os dados de teste do banco utilizado pela execução normal da API.

## Estrutura do projeto

.  
├── src/  
│ └── desafio-tecnico-todo/  
│ ├── Controllers/  
│ ├── DTOs/  
│ ├── Models/  
│ ├── Migrations/  
│ ├── AppDbContext.cs  
│ ├── Program.cs  
│ └── appsettings.json  
│  
├── tests/  
│ └── desafio-tecnico-todo.Tests/  
│ ├── CustomWebApplicationFactory.cs  
│ └── TodoTests.cs  
│  
└── MinhaSolucao.sln

## Principais componentes

**Controllers:** recebem as requisições HTTP e coordenam as operações da API.  
**DTOs:** definem os objetos utilizados na comunicação entre cliente e servidor.  
**Models:** representam as entidades e estruturas de domínio da aplicação.  
**Migrations:** armazenam as alterações versionadas do esquema do banco de dados.  
**AppDbContext:** gerencia o acesso ao banco de dados por meio do Entity Framework Core.  
**Program.cs:** configura os serviços, dependências e pipeline HTTP da aplicação.  
**Tests:** contém os testes automatizados, incluindo testes de integração dos endpoints.

## Decisões técnicas

**ASP.NET Core Web API**  
Foi utilizado ASP.NET Core para desenvolver uma API REST, separando as responsabilidades de recebimento das requisições e manipulação dos dados.

**Entity Framework Core**  
O Entity Framework Core foi escolhido para facilitar o acesso ao banco de dados por meio de entidades C#, utilizando LINQ e rastreamento de alterações.

**SQLite**  
O SQLite foi escolhido por sua simplicidade de configuração e por não exigir a instalação ou manutenção de um servidor de banco de dados separado.

**DTOs**  
Os DTOs permitem controlar os dados recebidos e retornados pela API, evitando expor diretamente toda a estrutura das entidades.

**Enum para status**  
O status das tarefas é representado por um enum (TodoStatus), garantindo um conjunto definido de estados possíveis: Pending, InProgress e Completed.

**Testes automatizados**  
Foram utilizados xUnit e WebApplicationFactory para testar os endpoints por meio de requisições HTTP. O SQLite em memória permite preparar cenários independentes sem utilizar os dados persistidos pela aplicação.

**Swagger / OpenAPI**  
O Swagger foi adotado para disponibilizar documentação interativa da API, facilitando a visualização e experimentação dos endpoints.

## Melhorias futuras

- Implementar usuários e autenticação.
- Associar tarefas aos respectivos usuários.
- Adicionar filtros por status e parâmetros de busca.
- Implementar paginação na listagem de tarefas.
- Aprimorar validações e tratamento global de exceções.
- Expandir a cobertura de testes automatizados.
- Implementar logs estruturados e monitoramento.
- Adicionar suporte a outros bancos de dados, como PostgreSQL.

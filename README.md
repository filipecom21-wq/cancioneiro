# Cancioneiro

Projeto de portfólio desenvolvido em C# e .NET para praticar fundamentos
de desenvolvimento backend, arquitetura em camadas, modelagem de
domínio, persistência de dados e testes automatizados.

> **Status:** V1 --- estrutura inicial e persistência implementadas.
> Nesta versão, o projeto ainda não disponibiliza uma API HTTP nem
> funcionalidades de autenticação.

## Objetivos

-   Praticar a construção de uma aplicação .NET com responsabilidades
    separadas.
-   Aplicar orientação a objetos e validações no domínio.
-   Persistir entidades com Entity Framework Core e PostgreSQL.
-   Organizar o acesso a dados com Repository Pattern e Unit of Work.
-   Utilizar injeção de dependência.
-   Criar testes automatizados para as regras do domínio.

## Tecnologias

-   C#
-   .NET 10
-   Entity Framework Core 10
-   PostgreSQL e Npgsql
-   Docker
-   xUnit

## Arquitetura da solução

A solução contém cinco projetos:

  ------------------------------------------------------------------------
  Projeto                              Responsabilidade
  ------------------------------------ -----------------------------------
  `Cancioneiro.Domain`                 Entidades, regras e exceções do
                                       domínio, contratos dos repositórios
                                       e Unit of Work.

  `Cancioneiro.Application`            Camada reservada aos casos de uso e
                                       à lógica de aplicação das próximas
                                       etapas.

  `Cancioneiro.Infrastructure`         EF Core, contexto do banco,
                                       migrations, repositórios, Unit of
                                       Work e registro dos serviços de
                                       infraestrutura.

  `Cancioneiro.Presentation.Console`   Ponto de entrada atual e composição
                                       das dependências.

  `Cancioneiro.Tests`                  Testes automatizados das regras do
                                       domínio.
  ------------------------------------------------------------------------

As entidades e regras de negócio não dependem do Entity Framework Core.
A configuração de persistência fica na camada de infraestrutura.

## O que foi implementado na V1

### Domínio

-   Entidade `Usuario`, com validações de nome, e-mail e hash de senha.
-   Entidade `Composicao`, associada a um usuário.
-   Validação de título obrigatório e associação da composição a um
    usuário.
-   Exceções `DomainException` e `EntidadeNaoEncontradaException`.

### Persistência

-   `CancioneiroDbContext` com Entity Framework Core.
-   Persistência em PostgreSQL por meio do Npgsql.
-   Migration inicial para criação das tabelas.
-   Repositórios de usuários e composições.
-   Unit of Work para coordenar alterações e executar
    `SaveChangesAsync`.
-   Registro das dependências por injeção de dependência.

### Testes

A suíte atual contém **19 testes unitários**, cobrindo validações das
entidades do domínio.

Execute-os com:

``` bash
dotnet test
```

## Pré-requisitos

-   .NET 10 SDK
-   Docker (ou PostgreSQL instalado localmente)
-   PostgreSQL em execução
-   Ferramenta `dotnet-ef` compatível com a versão do EF Core

Instale ou atualize a ferramenta EF Core CLI para a versão utilizada:

``` bash
dotnet tool install --global dotnet-ef --version 10.0.12
```

Se já estiver instalada:

``` bash
dotnet tool update --global dotnet-ef --version 10.0.12
```

## Configuração local

### 1. Prepare o PostgreSQL

Configure uma instância local com os seguintes dados esperados:

-   Host: `localhost`
-   Porta: `5432`
-   Banco: `cancioneiro`
-   Usuário: `cancioneiro`
-   Senha: definida localmente

Você pode utilizar Docker ou uma instalação local do PostgreSQL. Crie o
banco e o usuário antes de aplicar as migrations.

### 2. Configure a connection string com User Secrets

A connection string não deve ser armazenada no repositório. O
`appsettings.json` contém a chave de configuração com valor vazio; em
desenvolvimento, o valor é fornecido por User Secrets.

Na raiz da solução, execute:

``` bash
dotnet user-secrets set --project Cancioneiro.Presentation.Console "ConnectionStrings:CancioneiroDatabase" "Host=localhost;Port=5432;Database=cancioneiro;Username=cancioneiro;Password=SUA_SENHA"
```

Substitua `SUA_SENHA` pela senha definida na sua instância local.

O projeto de apresentação já possui um `UserSecretsId` configurado. Em
outro ambiente, se ainda não houver um identificador, inicialize User
Secrets:

``` bash
dotnet user-secrets init --project Cancioneiro.Presentation.Console
```

Não compartilhe nem faça commit de senhas ou connection strings reais.

## Executando o projeto

Na raiz da solução:

``` bash
dotnet build
dotnet run --project Cancioneiro.Presentation.Console
```

A aplicação de console atual valida a composição das dependências
registradas. Ela não oferece, nesta versão, interface de usuário ou
endpoints HTTP.

## Entity Framework Core e migrations

Para aplicar as migrations ao banco configurado:

``` bash
dotnet ef database update --project Cancioneiro.Infrastructure --startup-project Cancioneiro.Presentation.Console
```

Para listar as migrations:

``` bash
dotnet ef migrations list --project Cancioneiro.Infrastructure --startup-project Cancioneiro.Presentation.Console
```

## Verificações realizadas na V1

-   Build da solução concluído com sucesso.
-   19 testes unitários aprovados.
-   Conexão com PostgreSQL verificada durante os testes manuais de
    persistência.
-   Migration inicial aplicada; a última verificação confirmou que o
    banco estava atualizado.

## Roadmap

-   **V2 --- Autenticação:** cadastro, proteção de senha e autenticação
    com token.
-   **V3 --- Casos de uso:** operações de criação, consulta, atualização
    e exclusão de usuários e composições, com validações na camada de
    aplicação.
-   **V4 --- Evolução do domínio:** ampliação das regras e capacidades
    relacionadas às composições.
-   **V5 --- Testes de integração:** validação da persistência e dos
    fluxos com banco de dados.
-   **V6 --- Observabilidade e erros:** logging estruturado e tratamento
    centralizado de exceções.
-   **V7 --- Recursos adicionais:** histórico de versões, pesquisa e
    exportação.
-   **V8 --- Entrega e execução:** Docker Compose, documentação ampliada
    e integração contínua.

O roadmap representa planejamento; os itens ainda não implementados não
fazem parte das funcionalidades disponíveis na V1.

## Contexto

Este repositório é um projeto de portfólio e aprendizado prático em
desenvolvimento backend com C# e .NET. Seu escopo e sua arquitetura
evoluem conforme novas etapas são implementadas.
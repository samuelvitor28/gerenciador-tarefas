# Gerenciador de Tarefas

API REST desenvolvida em **C# e .NET 10** para gerenciamento de usuários, categorias e tarefas, utilizando SQLite e Entity Framework Core.

Este projeto foi desenvolvido para a disciplina de **Teste e Manutenção de Software**, com o objetivo de aplicar conceitos de testes automatizados e análise de cobertura de código.

## Tecnologias

<p>
  <img src="https://skillicons.dev/icons?i=cs,dotnet,sqlite" width="150" alt="C#, .NET e SQLite"/>
</p>

- **Backend:** C# 14, ASP.NET Core Web API (.NET 10).
- **Persistência:** Entity Framework Core e SQLite.
- **Testes:** xUnit, Moq e SQLite em memória.
- **Cobertura:** Coverlet.

## Funcionalidades

- Gerenciamento de usuários, categorias e tarefas.
- Controle de status e prioridade das tarefas.
- Filtros e buscas de tarefas.

## Testes e Cobertura

Foram implementados **111 testes automatizados**, distribuídos entre as camadas Services, Controllers, Repositories e Exceptions/DTO.

| Indicador | Resultado |
|---|---:|
| Testes aprovados | 111 |
| Testes com falha | 0 |
| Cobertura de linhas | 87,91% |
| Cobertura de branches | 87,50% |

A cobertura de linhas superou a meta mínima de 70% estabelecida para o trabalho.

## Execução

```bash
dotnet restore
dotnet run --project GerenciadorTarefas.Api
```

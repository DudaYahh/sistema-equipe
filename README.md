# Sistema Equipe

Sistema ASP.NET Core 8 (MVC) com SQL Server, usado para praticar Git em equipe.

## Como executar
1. Execute `Database/01_estrutura.sql` no SQL Server (ou use LocalDB).
2. Ajuste a string de conexão em `appsettings.json`.
3. `dotnet restore` e `dotnet run`.
4. Acesse `https://localhost:5001/Produtos`.

## Fluxo de trabalho com Git
- Sempre `git pull` antes de começar.
- Commits pequenos, com mensagens claras.
- Uma branch por tarefa e integração por Pull Request.

<h1>📝 Descrição da solução</h1>

A aplicação consiste em um sistema simples de gerenciamento de tarefas, permitindo cadastrar, listar, editar, excluir e filtrar tarefas.
O objetivo é demonstrar uma solução funcional utilizando ASP.NET Core, Entity Framework Core e SQLite, com uma interface limpa e direta.

<h1>📄 Resumo do projeto</h1>

O projeto implementa um CRUD de tarefas, onde cada tarefa possui título, descrição e status.
Inclui também um campo de busca com filtro case‑insensitive, permitindo localizar tarefas por qualquer parte do texto.

<h1>
🛠 Tecnologias utilizadas
</h1>

.NET 10

ASP.NET Core MVC

Entity Framework Core

SQLite

Razor Views

Bootstrap (para estilização)


<h1>
▶️ Como executar o projeto
</h1>

<h1>
1. Clonar o repositório
</h1>

git clone   git@github.com:hudson-carlos/projetoTCLHudson.git

cd MeuProjeto

cd ProjetoTCL


<h1>
2. Restaurar dependências
</h1>

dotnet restore

<h1>
3. Aplicar migrações (se existirem)
</h1>

dotnet ef database update

<h1>
4. Executar o projeto
</h1>

dotnet run

<h1>
 5. Acessar no navegador
</h1>

http://localhost:7274  ou  http://localhost:5172


<h1>
📂 Estrutura do projeto
</h1>

/Controllers
    TarefaController.cs   → Lógica de CRUD e filtro

/Models
    Tarefa.cs             → Modelo da entidade

/Data
    AppDbContext.cs       → Configuração do EF Core

/Views

    /Home

        Index.cshtml      → Listagem e filtro de tarefas

        Create.cshtml     → Cadastro

        Edit.cshtml       → Edição

        Delete.cshtml     → Exclusão

/appsettings.json         → Configuração do SQLite


<h1>
⚙️ Decisões técnicas
</h1>

✔ Uso de ASP.NET Core MVC

Escolhido pela simplicidade e organização em camadas (Model, View, Controller).

✔ Entity Framework Core

Facilita o acesso ao banco de dados e permite migrações rápidas.

✔ SQLite

Banco leve, ideal para projetos pequenos e demonstrações.


<h1>
🚀 Melhorias futuras
</h1>

Melhorar o design com componentes mais modernos

Implementar filtro avançado (status, data, prioridade)

Ignorar acentos na busca (normalização Unicode)

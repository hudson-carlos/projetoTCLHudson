📝 Descrição da solução
A aplicação consiste em um sistema simples de gerenciamento de tarefas, permitindo cadastrar, listar, editar, excluir e filtrar tarefas.
O objetivo é demonstrar uma solução funcional utilizando ASP.NET Core, Entity Framework Core e SQLite, com uma interface limpa e direta.

📄 Resumo do projeto
O projeto implementa um CRUD de tarefas, onde cada tarefa possui título, descrição e status.
Inclui também um campo de busca com filtro case‑insensitive, permitindo localizar tarefas por qualquer parte do texto.

🛠 Tecnologias utilizadas
.NET 10

ASP.NET Core MVC

Entity Framework Core

SQLite

Razor Views

Bootstrap (para estilização)


▶️ Como executar o projeto
1. Clonar o repositório

git clone https://github.com/seu-repositorio.git
cd MeuProjeto
cd ProjetoTCL


2. Restaurar dependências

dotnet restore

3. Aplicar migrações (se existirem)

dotnet ef database update

4. Executar o projeto

dotnet run

http://localhost:5000


📂 Estrutura do projeto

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


⚙️ Decisões técnicas
✔ Uso de ASP.NET Core MVC
Escolhido pela simplicidade e organização em camadas (Model, View, Controller).

✔ Entity Framework Core
Facilita o acesso ao banco de dados e permite migrações rápidas.

✔ SQLite
Banco leve, ideal para projetos pequenos e demonstrações.


🚀 Melhorias futuras

Melhorar o design com componentes mais modernos

Implementar filtro avançado (status, data, prioridade)

Ignorar acentos na busca (normalização Unicode)


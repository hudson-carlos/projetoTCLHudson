using Microsoft.EntityFrameworkCore;
using ProjetoTCL.Models;

namespace ProjetoTCL.Data
{
    public class AppDbContextModel : DbContext
    {
        public AppDbContextModel(DbContextOptions<AppDbContextModel> options)
            : base(options)
        {
        }

        public DbSet<TarefaModel> Tarefas { get; set; }
    }
}
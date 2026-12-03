using ProjetoPortifolio.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjetoPortifolio.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Turma> Turma { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Aluno> Aluno { get; set; }
        public DbSet<Projetos> Projetos { get; set; }

    }
}
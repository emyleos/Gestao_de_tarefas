using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using WebApp.Models;

namespace WebApp.Data
{
    public class WebAppContext : DbContext
    {
        public WebAppContext (DbContextOptions<WebAppContext> options)
            : base(options)
        {
        }

        public DbSet<WebApp.Models.Usuario> Usuario { get; set; } = default!;
        public DbSet<WebApp.Models.Tarefa> Tarefa { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasMany(e => e.Tarefas)
                .WithOne(e => e.Usuario)
                .HasForeignKey(e => e.UsuarioId)
                .HasPrincipalKey(e => e.Id);
        }
    }
}

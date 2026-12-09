using System;
using System.Collections.Generic;
using System.Text;

using DiarioDeBordoDomain;
using Microsoft.EntityFrameworkCore;

namespace DiarioDeBordoRepository.Context
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Motocicleta> Motocicletas { get; set; }
        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<Manutencao> Manutencoes { get; set; }
        public DbSet<Customizacao> Customizacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Os mapeamentos (Mapping) entrarão aqui no próximo passo
        }
    }
}
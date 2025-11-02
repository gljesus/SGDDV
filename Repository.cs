using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Trabalho;

namespace Trabalho
{
    public class Repository : DbContext

    {
        private static readonly String _connectionParams = @"server=127.0.0.1;port=3307;uid=root;pwd=;database=trabalho";

         public DbSet<Usuario> Usuarios { get; set; }
         public DbSet<Credencial> Credenciais { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Item> Itens { get; set; }
        public DbSet<Vendedor> Vendedores { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        private void AdicionarAdministradorPadrao()
        {
            if (!Usuarios.Any())
            {
                var credencialPadrao = new Credencial
                {
                    Nome = "admin",
                    Senha = "admin",
                    Gerente = true
                };

                // ALTERAÇÃO: Criar como Vendedor em vez de Usuario
                var usuarioPadrao = new Vendedor()
                {
                    Nome = "Admin",
                    Email = "admin@gmail.com",
                    Telefone = "(31) 9 999999999",
                    Matricula = 1001, // Vendedor precisa de matrícula
                    Credencial = credencialPadrao
                };

                Usuarios.Add(usuarioPadrao); // O EF entende que Vendedor herda de Usuario
                SaveChanges();
            }
        }
    
        


        public Repository()
        {
          
            Database.EnsureCreated();

         
            if (!Usuarios.Any())
            {
                AdicionarAdministradorPadrao();
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseMySQL(_connectionParams);
        }
    }
}

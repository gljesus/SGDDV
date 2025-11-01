using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TrabalhoGgM
{
    public class Repository : DbContext

    {
        private static readonly String _connectionParams = @"server=127.0.0.1;port=3307;uid=root;pwd=;database=trabalhoggm";

         public DbSet<Usuario> Usuarios { get; set; }
      
         public DbSet<Credencial> Credenciais { get; set; }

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

                var usuarioPadrao = new Usuario()
                {
                    Nome = "Admin",
                    Email = "admin@gmail.com",
                    Telefone = "(31) 9 999999999",
                    Credencial = credencialPadrao
                };

                Usuarios.Add(usuarioPadrao);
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

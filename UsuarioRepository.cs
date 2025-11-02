using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public class UsuarioRepository
    {
        public static void SaveOrUpdate(Usuario usuario)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (usuario.Id == 0)
                    {
                        // Se o ID for 0, é um NOVO usuário
                        dbContext.Usuarios.Add(usuario);
                    }
                    else
                    {
                        // Se tem ID, é uma ATUALIZAÇÃO
                        dbContext.Entry(usuario).State = EntityState.Modified;

                        // Esta parte é essencial: Avisa o banco que a Credencial (Perfil/Senha) pode ter mudado
                        if (usuario.Credencial != null)
                        {
                            dbContext.Entry(usuario.Credencial).State = EntityState.Modified;
                        }
                    }

                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static bool UsuarioExiste(string nomeUsuario)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {

                    string nomeUsuarioLower = nomeUsuario.ToLower();


                    return dbContext.Usuarios
                                  .Any(u => u.Credencial.Nome.ToLower() == nomeUsuarioLower);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

      //Email já existe (Antigo)

      // public static bool EmailExiste(string email, int idExcecao = 0)
      // {
      //    
      //     using (var db = new Repository())
      //   {
      //
      //        return db.Usuarios.Any(u => u.Email.ToLower() == email.ToLower() && u.Id != idExcecao);
      //    }
      //  }




          public static bool EmailExiste(string email, ulong idExcecao = 0)
        {
            using (var db = new Repository())
            {
                // Verifica se o e-mail bate E se o ID NÃO é o da exceção
                return db.Usuarios.Any(u => u.Email.ToLower() == email.ToLower() && u.Id != idExcecao);
            }
        }

        public static bool TelefoneExiste(string telefone, ulong idExcecao = 0)
        {
            using (var db = new Repository())
            {
                return db.Usuarios.Any(u => u.Telefone == telefone && u.Id != idExcecao);
            }
        }



    }
}

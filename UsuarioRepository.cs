using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace TrabalhoGgM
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
                        dbContext.Usuarios.Add(usuario);
                    }
                    else
                    {
                        dbContext.Entry(usuario).State
                            = EntityState.Modified;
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
    }
}

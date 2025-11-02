using System;
using System.Linq;
using Microsoft.EntityFrameworkCore; // Importante para EntityState
using Trabalho; // Para acessar a classe Cliente

namespace Trabalho
{
    public class ClienteRepository
    {
        public static void SaveOrUpdate(Cliente cliente)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    // Verifica se é novo (Id == 0)
                    if (cliente.Id == 0)
                    {
                        dbContext.Clientes.Add(cliente);
                    }
                    else
                    {
                        // Atualiza existente
                        dbContext.Entry(cliente).State = EntityState.Modified;
                    }

                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw; // Repassa o erro para ser tratado se necessário
            }
        }
        public static void Remove(ulong id)
        {
            using (var db = new Repository())
            {
                // Busca o cliente pelo ID
                var cliente = db.Clientes.Find(id);

                // Se achou, deleta
                if (cliente != null)
                {
                    db.Clientes.Remove(cliente);
                    db.SaveChanges();
                }
            }
        }
        public static List<Cliente> FindClientesComPendencias()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    // Busca clientes que tenham QUALQUER compra (Any) com Estado == PENDENTE
                    // O Include garante que o Entity Framework entenda a relação, embora no Where ele traduza para SQL
                    return dbContext.Clientes
                        .Include(c => c.Compras)
                        .Where(c => c.Compras.Any(compra => compra.Estado == Estado.PENDENTE))
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static bool CpfExiste(string cpf)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    // Verifica se existe algum cliente com esse CPF
                    return dbContext.Clientes.Any(c => c.Cpf == cpf);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static bool TelefoneExiste(string telefone)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes.Any(c => c.Telefone == telefone);
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        public static Cliente? FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes.Find(id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Cliente? FindByIdWithHistorico(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    // O comando 'Include' traz as tabelas relacionadas
                    return dbContext.Clientes
                        .Include(c => c.Compras)                  // Traz as compras
                        .ThenInclude(compra => compra.Pagamentos) // Traz os pagamentos de cada compra
                        .FirstOrDefault(c => c.Id == id);
                }
            }
            catch (Exception)
            {
                return null; // Se der erro, retorna nulo para não travar
            }
        }

        public static List<Cliente> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        } 

        public static List<Cliente> FindByParcialName(String nome)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes
                        .Where(c => c.Nome!.Contains(nome))
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void Delete(Cliente cliente)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Attach(cliente);
                    dbContext.Clientes.Remove(cliente);
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        } 
    }
}

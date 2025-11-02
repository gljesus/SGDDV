using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{

    internal class CategoriaRepository
    {
        public static void SaveOrUpdate(Categoria categoria)
    {
        try
        {
            using (Repository dbContext = new Repository())
            {
                // Se o ID for 0, é um novo cadastro (INSERT)
                if (categoria.Id == 0)
                {
                    dbContext.Categorias.Add(categoria);
                }
                else
                {
                    // Se já tem ID, é uma atualização (UPDATE)
                    dbContext.Entry(categoria).State = EntityState.Modified;
                }

                dbContext.SaveChanges();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public static List<Categoria> FindAll()
    {
        try
        {
            using (Repository dbContext = new Repository())
            {
                // Retorna todas as categorias do banco
                return dbContext.Categorias.ToList();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public static Categoria FindById(int id)
    {
        try
        {
            using (Repository dbContext = new Repository())
            {
                return dbContext.Categorias.Find(id);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

        public static void Delete(ulong id)
        {
            using (var db = new Repository())
            {
                // 1. Busca a categoria pelo ID
                var categoria = db.Categorias.Find(id);

                // 2. Se encontrou, remove
                if (categoria != null)
                {
                    db.Categorias.Remove(categoria);
                    db.SaveChanges();
                }
            }
        }
        public static void Save(Categoria categoria)
        {
            using (var db = new Repository())
            {
                if (categoria.Id == 0)
                {
                    // Se o ID é 0, é uma categoria NOVA -> Adicionar
                    db.Categorias.Add(categoria);
                }
                else
                {
                    // Se tem ID, é uma categoria EXISTENTE -> Atualizar
                    db.Categorias.Update(categoria);
                }

                db.SaveChanges(); // Confirma as alterações no banco
            }
        }

        public static void Remove(Categoria categoria)
    {
        try
        {
            using (Repository dbContext = new Repository())
            {
                // Anexa o objeto para garantir que o Entity Framework o rastreie antes de remover
                dbContext.Categorias.Attach(categoria);
                dbContext.Categorias.Remove(categoria);

                dbContext.SaveChanges();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

        public static bool CategoriaExiste(string nome)
        {
            using (var db = new Repository())
            {
                // Verifica se existe alguma categoria com esse nome
                // O ToLower garante que "Bebidas" e "bebidas" sejam iguais
                return db.Categorias.Any(c => c.Nome.ToLower() == nome.ToLower());
            }
        }
    }
}
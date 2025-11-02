using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    internal class ProdutoRepository
    {
        public static void SaveOrUpdate(Produto produto)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    // Importante: Como o objeto 'Categoria' veio de outro lugar (da combobox),
                    // precisamos "anexá-lo" para o banco saber que ela já existe e não tentar salvar de novo.
                    if (produto.Categoria != null)
                    {
                        dbContext.Categorias.Attach(produto.Categoria);
                    }

                    // Verifica se é um cadastro novo (Id == 0) ou edição
                    if (produto.Id == 0)
                    {
                        dbContext.Produtos.Add(produto);
                    }
                    else
                    {
                        dbContext.Entry(produto).State = EntityState.Modified;
                    }

                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Produto> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Produtos.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Produto? FindByIdWithCategoria(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Produtos
                            .Include(p => p.Categoria)
                            .FirstOrDefault(p => p.Id == id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        } //

        public static List<Produto> FindAllWithCategoria()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Produtos.Include("Categoria").ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        } //

        public static List<Produto>? FindByParcialNameWithCategoria(String nome)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Produtos
                        .Where(c => c.Nome!.Contains(nome))
                        .Include("Categoria")
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        } //
    }
}

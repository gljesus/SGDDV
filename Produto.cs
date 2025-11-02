using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trabalho;


namespace Trabalho
{
    public class Produto
    {
        [Key]
        public UInt64 Id { get; set; }
        public String Nome { get; set; }
        public Decimal Preco { get; set; }
        public UInt32 Estoque { get; set; }
        public UInt32 EstoqueMinimo { get; set; } = 10;
        public Boolean Ativo { get; set; } = true;

        public UInt64 CategoriaId { get; set; }


        [ForeignKey("CategoriaId")]
        public Categoria Categoria { get; set; }
    }
}

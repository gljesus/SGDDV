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
    public class Item
    {
        private Produto _produto;
        public Produto Produto
        {
            get => _produto;
            set
            {
                _produto = value;
                PrecoUnitario = _produto.Preco;
            }
        }
        public Compra Compra { get; set; }

        public UInt64 Id { get; set; }
        public UInt32 Quantidade { get; set; }
        public Decimal PrecoUnitario { get; set; }
        public Decimal Desconto { get; set; }

        public Decimal CalcularTotal()
        {
            return ((PrecoUnitario - (PrecoUnitario * Desconto)) * Quantidade); 
        }

        [Required]
        [ForeignKey("produto_id")]
        public UInt64 ProdutoId { get; set; } 

        [Required]
        [ForeignKey("compra_id")]
        public UInt64 CompraId { get; set; } 
    }
}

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
    [Table("Compra")]

    public class Compra
    {


        [Key]
        public UInt64 Id { get; set; }

     
        public UInt64 UsuarioId { get; set; }  

        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; }  

        public UInt64 Numero { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Efetivacao { get; set; }
        public Decimal Comissao { get; set; }
        public Estado Estado { get; set; } = Estado.PENDENTE;


        public List<Pagamento> Pagamentos { get; set; }
        public List<Item> Itens { get; set; }
        public Cliente Cliente { get; set; }

        public Compra()
        {
            Pagamentos = new List<Pagamento>();
            Itens = new List<Item>();
            Inicio = DateTime.Now;
            Estado = Estado.PENDENTE;
        }

        public Decimal CalcularTotal()
        {
            Decimal total = 0;
            foreach (Item i in Itens!)
            {
                total += i.CalcularTotal();
            }
            return total;
        }

        public Decimal CalcularComissao()
        {
            var comissao = CalcularTotal() * 0.01m;
            return comissao;
        }
    }

}

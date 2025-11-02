using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{ 
public class Pagamento
{
        public UInt64 Id { get; set; }
        public UInt64 CompraId { get; set; }
        public Decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; } // Confirme este nome
        public DateTime? DataPagamento { get; set; } // Adicione este (pode ser nulo)
        public String FormaPagamento { get; set; }


    }
}
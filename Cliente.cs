using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trabalho;

namespace Trabalho
{
    public class Cliente
    {
        public UInt64 Id { get; set; }
        public String Nome { get; set; }
        public String Telefone { get; set; }
        public String Cpf { get; set; }
   
        public List<Compra> Compras { get; set; }

        public Boolean PodeRealizarNovaCompra(Boolean autorizadoGerente = false)
        {
            if (this.Compras == null || !this.Compras.Any()) return true;

            foreach (var compra in this.Compras)
            {
                if (compra == null || compra.Pagamentos == null) continue;
                if (compra.Estado == Estado.CANCELADA) continue;

                // --- CORREÇÃO AQUI ---
                var existeParcelaVencida = compra.Pagamentos.Any(p =>
                    // 1. Use DataVencimento (não Vencimento)
                    p.DataVencimento < DateTime.Now &&

                    // 2. Verifica se NÃO tem data de pagamento (é nulo)
                    p.DataPagamento == null
                );

                if (existeParcelaVencida)
                {
                    if (autorizadoGerente) return true;
                    return false;
                }
            }
            return true;
        }
    }
}

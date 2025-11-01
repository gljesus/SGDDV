using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoGgM
{
  public class Usuario
    {
        public UInt64 Id {  get; set; }
        public String? Nome { get; set; }
        public String? Telefone { get; set; }

        [Required]
        public String Email { get; set; }

        [ForeignKey("credencialid")]
        public Credencial Credencial { get; set; }  
    }
}

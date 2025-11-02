using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{

    [Table("Categoria")]
    public class Categoria
    {

       

        [Key]
        public UInt64 Id { get; set; }
        public String Nome { get; set; }
    }
}
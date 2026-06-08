using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmprestimo.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }

        public int LisvroId { get; set; }

        public int UsuarioId { get; set; }

        public DateTime MDataEmprestimo { get; set; } = DateTime.Now;

        public DateTime DataDevolucao { get; set; }
    }
}

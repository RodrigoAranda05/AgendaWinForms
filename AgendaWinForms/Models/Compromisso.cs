using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaWinForms.Models
{
    public class Compromisso
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime DataHora { get; set; }
        public string Recorrencia { get; set; }
        public string Categoria { get; set; } 
        public int LembreteMinutosAntes { get; set; }
        public bool Concluido { get; set; }
    }
}

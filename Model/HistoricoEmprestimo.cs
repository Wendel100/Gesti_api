using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Gesti_api.Model
{
    public class HistoricoEmprestimo 
    {
        public HistoricoEmprestimo(){}
        [Key]
        public int Cod_Historico { get; set; }
        public string? Nome { get; set; }
         public string? Serie { get; set; }
        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
         public string? Setor { get; set; }
        public DateTime DataEmprestimo { get; set; } = DateTime.Now;
        public DateTime? DataDevolucao { get; set; }
    }
}
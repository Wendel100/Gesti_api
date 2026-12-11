using System.ComponentModel.DataAnnotations;
using Gesti_api.Model;

public class Emprestimos
{
    [Key]
    public int Cod_Emprestimo { get; set; }
        public string? Nome { get; set; }
         public string? Serie { get; set; }
        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
         public string? Setor { get; set; }
        public DateTime DataEmprestimo { get; set; } = DateTime.Now;
        public DateTime? DataDevolucao { get; set; }
        // Relação com o equipamento disponivel
        public EquipamentoDisponivel? EquipamentoDisp { get; set; }
    }
namespace Gesti_api.Model
{
    public class Emprestimos
    {
        public int Cod_Emprestimos { get; set; }
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
         public string? Setor { get; set; }

        public DateTime DataTime { get; set; } = DateTime.Now;

        public EquipamentoDisponivel? Equipamento { get; set; }
    }
}
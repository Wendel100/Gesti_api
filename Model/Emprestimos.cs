namespace Gesti_api.Model
{
    public class Emprestimos
    {
        public int Cod_Emprestimo { get; set; }
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
         public string? Setor { get; set; }
        public DateTime DataTime { get; set; } = DateTime.Now;
        // Relação com o equipamento disponivel
        public int Cod_EquipDisp { get; set; }
        public EquipamentoDisponivel? EquipamentoDisp { get; set; }
    }
}
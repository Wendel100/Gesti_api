namespace Gesti_api.Model
{
    public class EquipamentoDisponivel
    {
        public int Cod_Disponivel { get; set; }
        public string? Modelo { get; set; }
        public string? Serie { get; set; }

         public bool Ativo { get; set; } = false;    
    }
}
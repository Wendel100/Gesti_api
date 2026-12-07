using System.ComponentModel.DataAnnotations;

namespace Gesti_api.Model
{
    public class Equipamentos
    {
        [Key]
        public int Cod_Equip { get; set; }
        public string? Modelo { get; set; }
        public string? Serie { get; set; }
    }
}
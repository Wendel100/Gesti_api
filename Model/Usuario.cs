using System.ComponentModel.DataAnnotations;

namespace Gesti_api.Model
{
    public class Usuario
    {
           public Usuario()
        {

        }
        public Usuario(int id, string nome, string telefone , string email,string setor, DateTime dateTime)
        {
            Cod_Usuario = id;
            Nome = nome;
            Telefone = telefone;
            Email = email;
            Setor = setor;
            DataTime = dateTime;
        }
        [Key]
        public int Cod_Usuario { get; set; }
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Setor { get; set; }
        public DateTime DataTime { get; set; } = DateTime.Now;
        public Equipamentos? Equipamento { get; set; }
    }
    }
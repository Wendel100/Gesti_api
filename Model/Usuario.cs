namespace Gesti_api.Model
{
    public class Usuario
    {
           public Usuario()
        {

        }
        public Usuario(int id, string nome, string telefone , string email, DateTime dateTime)
        {
            Cod_Usuario = id;
            Nome = nome;
            Telefone = telefone;
            Email = email;
            DataTime = dateTime;
        }
        public int Cod_Usuario { get; set; }
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Setor { get; set; }
        public DateTime DataTime { get; set; } = DateTime.Now;
        public Equipamentos? Equipamento { get; set; }
    }
    }
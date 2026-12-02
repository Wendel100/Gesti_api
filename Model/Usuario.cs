namespace Gesti_api.Model
{
    public class Usuario
    {
           public Usuario()
        {

        }
        public Usuario(int id, string nome, string setor, string modelo, string serie, DateTime dateTime)
        {
            Id = id;
            Nome = nome;
            Setor = setor;
            Modelo = modelo;
            Serie = serie;
            DataTime = dateTime;
        }

        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Setor { get; set; }
        public string? Modelo { get; set; }
        public string? Serie { get; set; }
        public DateTime DataTime { get; set; } = DateTime.Now;

    }
    }
using Gesti_api.Model;

namespace Gesti_api.Services
{
    public interface IGestiService
    {
        Usuario Add(Usuario usuario);
        List<Usuario> GetAll();
        List<Usuario> ListPorNome(string nome);
        Usuario ListPorId(int id);
        Usuario Delete(int id);
        Usuario Edit(Usuario usuario);
        Usuario GetById(int id);
    }
}
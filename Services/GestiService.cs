using Gesti_api.Db;
using Gesti_api.Model;

namespace Gesti_api.Services
{
    public class GestiService : IGestiService
    {
        readonly BancoContext _bancoContext;

        public GestiService(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        public Usuario Add(Usuario usuario)
        {
            _bancoContext.Users.Add(usuario);
            _bancoContext.SaveChanges();
            return usuario;
        }

        public Usuario Delete(Usuario usuario)
        {
             var usuarioExistente = _bancoContext.Users.Find(usuario.Id);
            if (usuarioExistente != null)
            {
                _bancoContext.Users.Remove(usuarioExistente);
                _bancoContext.SaveChanges();
                return usuarioExistente;
            }
            return null;
        }

        public Usuario Edit(Usuario usuario)
        {
            Usuario user = ListPorId(usuario.Id);
            user.Nome = usuario.Nome;
            user.Setor = usuario.Setor;
            user.Modelo = usuario.Modelo;
            user.Serie = usuario.Serie;

            _bancoContext.Users.Update(user);
            _bancoContext.SaveChanges();
            return user;
        }
        public List<Usuario> GetAll()
        {
            throw new NotImplementedException();
        }

        public Usuario GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Usuario ListPorId(int id)
        {
            throw new NotImplementedException();
        }

        public List<Usuario> ListPorNome(string nome)
        {
            throw new NotImplementedException();
        }
    }
}
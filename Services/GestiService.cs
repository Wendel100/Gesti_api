using Gesti_api.Db;
using Gesti_api.Model;
using Microsoft.EntityFrameworkCore;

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
        public Usuario Delete(int id)
        {
             var usuarioExistente = _bancoContext.Users.Find(id);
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
            Usuario user = ListPorId(usuario.Cod_Usuario);
            user.Nome = usuario.Nome;
            user.Telefone = usuario.Telefone;
            user.Email = usuario.Email;
            user.Setor = usuario.Setor;

            _bancoContext.Users.Update(user);
            _bancoContext.SaveChanges();
            return user;
        }
        public List<Usuario> GetAll()
        {
            return _bancoContext.Users
        .Include(u => u.Equipamento)
        .ToList();
}

        public Usuario? GetById(int id)
        {
            return _bancoContext.Users.FirstOrDefault(u => u.Cod_Usuario == id);
        }

        public Usuario? ListPorId(int id)
        {
            return _bancoContext.Users.FirstOrDefault(x => x.Cod_Usuario == id);
        }

        public List<Usuario> ListPorNome(string nome)
        {
            if (string.IsNullOrEmpty(nome))
            {
                return _bancoContext.Users.ToList();
            }
            return _bancoContext.Users.Where(u => u.Nome.ToLower().Contains(nome.ToLower())).ToList();
        }
    }
}
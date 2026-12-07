using Gesti_api.Db;
using Gesti_api.Model;

namespace Gesti_api.Services
{
public class EmprestimoService : IEmprestimoService
{
     readonly BancoContext _bancoContext;

        public EmprestimoService(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

public List<Usuario> BuscarEquip(int id)
{
    return _bancoContext.Users
        .Where(u => u.Equipamento.Cod_Equip == id)
        .ToList();
}
    }
}
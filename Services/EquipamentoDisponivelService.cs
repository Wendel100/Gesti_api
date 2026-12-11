using Gesti_api.Db;
using Gesti_api.Model;

namespace Gesti_api.Services
{
    public class EquipamentoDisponivelService : IEquipamentoDisponivel
    {
        readonly BancoContext _bancoContext;

        public EquipamentoDisponivelService(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        public EquipamentoDisponivel BuscarEquip(int id)
        {
            return _bancoContext.EquipamentoDisponivel.FirstOrDefault(u => u.Cod_Disponivel == id);
        }

        public List<EquipamentoDisponivel> TodosEquipDisp()
        {
          return _bancoContext.EquipamentoDisponivel.ToList();
        }
    }
}
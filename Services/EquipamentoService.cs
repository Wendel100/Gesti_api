using Gesti_api.Db;
using Gesti_api.Model;

namespace Gesti_api.Services
{
    public class EquipamentoService : IEquipamentoService
    {
        readonly BancoContext _bancoContext;

        public EquipamentoService(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }
        public List<EquipamentoDisponivel> GetEquipamentoPorSerie(string serie)
        {
            if (string.IsNullOrEmpty(serie))
            {
                return _bancoContext.EquipamentoDisponivel.ToList();
            }
            return _bancoContext.EquipamentoDisponivel.Where(u => u.Serie.ToLower().Contains(serie.ToLower())).ToList();
        }
        }
    }
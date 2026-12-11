using Gesti_api.Model;

namespace Gesti_api.Services
{
    public interface IEquipamentoService
    {
        List<EquipamentoDisponivel> GetEquipamentoPorSerie(string serie);
    }
}
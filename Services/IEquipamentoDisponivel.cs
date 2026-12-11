using Gesti_api.Model;

namespace Gesti_api.Services
{
    public interface IEquipamentoDisponivel
    {
        EquipamentoDisponivel BuscarEquip(int id);
         //EquipamentosDispnovel
        List<EquipamentoDisponivel> TodosEquipDisp();

    }
}
using Gesti_api.Model;

namespace Gesti_api.Services
{
    public interface IEquipamentoService
    {
         //EquipamentosDispnovel
        EquipamentoDisponivel GetEquipamentoPorSerie(string serie);
        void UpdateEquipamento(EquipamentoDisponivel equipamento);
        List<Equipamentos> ItemAll();
        EquipamentoDisponivel AddPorItem(EquipamentoDisponivel equipamento);
        EquipamentoDisponivel DeleteItem(EquipamentoDisponivel equipamento);
        EquipamentoDisponivel GetByIdItem(int id);
    }
}
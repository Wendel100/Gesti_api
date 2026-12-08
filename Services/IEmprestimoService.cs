using Gesti_api.Model;

namespace Gesti_api.Services
{
    public interface IEmprestimoService
    {
        List<Usuario> BuscarEquip(int id);
        Emprestimos AddEmprestimo(Emprestimos emprestimo);
        List<Emprestimos> GetEmprestimo();
        Emprestimos DeleteEmprestimo(Emprestimos emprestimo);
          //Historico
        List<HistoricoEmprestimo> GetHistorico();
        void SaveHistorico(Emprestimos emprestimo);
        byte[] GerarHistoricoUsuariosExcel(IEnumerable<HistoricoEmprestimo> historico);
    }
}
using ClosedXML.Excel;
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

        public Emprestimos AddEmprestimo(Emprestimos emprestimo)
        {
            _bancoContext.Emprestimo.Add(emprestimo);
            _bancoContext.SaveChanges();
             return emprestimo;
        }

        public List<Usuario> BuscarEquip(int id)
{
    return _bancoContext.Users
        .Where(u => u.Equipamento.Cod_Equip == id)
        .ToList();
}

        public Emprestimos DeleteEmprestimo(Emprestimos emprestimo)
        {
            _bancoContext.Emprestimo.Remove(emprestimo);
            _bancoContext.SaveChanges();
            return emprestimo;
        }

        public byte[] GerarHistoricoUsuariosExcel(IEnumerable<HistoricoEmprestimo> historico)
        {
            
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Histórico de Usuários");

                // Cabeçalhos
                worksheet.Cell(1, 1).Value = "Nome";
                worksheet.Cell(1, 2).Value = "Setor";
                worksheet.Cell(1, 3).Value = "Serie";
                worksheet.Cell(1, 4).Value = "Telefone";
                worksheet.Cell(1, 5).Value = "Endeço";
                worksheet.Cell(1, 6).Value = "Data de devolução";

                // Conteúdo
                int linha = 2;
                foreach (var item in historico)
                {
                    worksheet.Cell(linha, 1).Value = item.Nome;
                    worksheet.Cell(linha, 2).Value = item.Setor;
                    worksheet.Cell(linha, 3).Value = item.Serie;
                    worksheet.Cell(linha, 4).Value = item.Telefone;
                    worksheet.Cell(linha, 5).Value = item.Endereco;
                    worksheet.Cell(linha, 6).Value = item.DataDevolucao?.ToString("dd/MM/yyyy HH:mm");
                    linha++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        public List<Emprestimos> GetEmprestimo()
        {
            return _bancoContext.Emprestimo.ToList();
        }

        public List<HistoricoEmprestimo> GetHistorico()
        {
            return _bancoContext.EmprestimoHistoricos.ToList();
        }

        public void SaveHistorico(Emprestimos emprestimo)
        {
            var historico = new HistoricoEmprestimo();

            historico.Nome = emprestimo.Nome;
            historico.Setor = emprestimo.Setor;
            historico.Serie = emprestimo.Serie;
            historico.Telefone = emprestimo.Telefone;
            historico.Endereco = emprestimo.Endereco;
            historico.DataDevolucao = emprestimo.DataDevolucao;

            _bancoContext.EmprestimoHistoricos.Add(historico);
            _bancoContext.SaveChanges();
        }
    }
}
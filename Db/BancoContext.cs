using Gesti_api.Model;
using Microsoft.EntityFrameworkCore;

namespace Gesti_api.Db
{
    public class BancoContext(DbContextOptions<BancoContext> options)
        : DbContext(options)
    {
        public DbSet<Usuario> Users { get; set; }
        public DbSet<Equipamentos> Equipamento { get; set; }
        public DbSet<EquipamentoDisponivel> EquipamentoDisponivel { get; set; }
        public DbSet<Emprestimos> Emprestimo { get; set; }

        public DbSet<HistoricoEmprestimo> EmprestimoHistoricos { get; set; }
    }
}
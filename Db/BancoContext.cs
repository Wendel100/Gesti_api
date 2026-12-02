using Gesti_api.Model;
using Microsoft.EntityFrameworkCore;

namespace Gesti_api.Db
{
    public class BancoContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Usuario> Users { get; set; }
        
    }
}
using Microsoft.EntityFrameworkCore;

namespace NguyenVietAnh_231230710_de01.Models
{
    public class NvaContext : DbContext
    {
        public NvaContext() { }
        public NvaContext(DbContextOptions<NvaContext> options) : base(options) { }

        public DbSet<NvaComputer> NvaComputers { get; set; }

    }
}

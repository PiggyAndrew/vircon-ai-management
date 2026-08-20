using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HkSzBim.Infrastructure.Data;

public class HkSzBimDbContextFactory : IDesignTimeDbContextFactory<HkSzBimDbContext>
{
    public HkSzBimDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<HkSzBimDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=hk_sz_bim;Username=postgres;Password=postgres");
        return new HkSzBimDbContext(optionsBuilder.Options);
    }
}

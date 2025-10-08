using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Data
{
    public class EFCoreDBContext:DbContext
    {
        public EFCoreDBContext(DbContextOptions<EFCoreDBContext> options):base(options)
        {
            
        }
    }
}

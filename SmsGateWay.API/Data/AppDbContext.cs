using Microsoft.EntityFrameworkCore;
using SmsGateWay.API.Models;

namespace SmsGateWay.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<SmsGatewayConfig> SmsGatewayConfigs => Set<SmsGatewayConfig>();
    }
}

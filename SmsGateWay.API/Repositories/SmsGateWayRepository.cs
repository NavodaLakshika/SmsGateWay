using SmsGateWay.API.Data;
using SmsGateWay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace SmsGateWay.API.Repositories
{
    public interface ISmsGateWayRepository
    {
        Task<IEnumerable<SmsGatewayConfig>> GetAllAsync();
        Task<SmsGatewayConfig?> GetByIdAsync(int id);
        Task AddAsync(SmsGatewayConfig item);

        void Update(SmsGatewayConfig item);
        void Delete(SmsGatewayConfig item);
        Task SaveChangesAsync();

    }

    public class SmsGateWayRepository : ISmsGateWayRepository
    {
        private readonly AppDbContext _context;
        public SmsGateWayRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SmsGatewayConfig>> GetAllAsync()
        {
            return await _context.SmsGatewayConfigs.ToListAsync();
        }
        public async Task<SmsGatewayConfig?> GetByIdAsync(int id)
        {
            return await _context.SmsGatewayConfigs.FindAsync(id);
        }
        public async Task AddAsync(SmsGatewayConfig item)
        {
            await _context.SmsGatewayConfigs.AddAsync(item);
            
        }
        public void Update(SmsGatewayConfig item)
        {
            _context.SmsGatewayConfigs.Update(item);
           
        }
        public void Delete(SmsGatewayConfig item)
        {
            _context.SmsGatewayConfigs.Remove(item);
           
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

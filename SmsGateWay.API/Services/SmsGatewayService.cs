using Microsoft.EntityFrameworkCore;
using SmsGateWay.API.Data;
using SmsGateWay.API.DTOs;
using SmsGateWay.API.Models;
using SmsGateWay.API.Repositories;

namespace SmsGateWay.API.Services
{
    public class SmsGatewayService : ISmsGatewayService
    {
        private readonly ISmsGateWayRepository _repository;
        private readonly ILogger<SmsGatewayService> _logger;

        public SmsGatewayService(ISmsGateWayRepository repository, ILogger<SmsGatewayService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<ItemResponse>>GetAllAsync()
        {
            _logger.LogInformation("Fetching all items from database.");
            var smsgatewayconfigs = await _repository.GetAllAsync();

            return smsgatewayconfigs.Select(i => new ItemResponse
            {
                Id = i.Id,
                GatewayName = i.GatewayName,
                GatewayUrl = i.GatewayUrl,
                Username = i.Username,
                SenderId = i.SenderId,
                UrlTemplate = i.UrlTemplate,
                CreatedAt = i.CreatedAt

            });
        }

        public async Task<ItemResponse?> GetByIdAsync(int id)
        {
            var smsgatewayconfig = await _repository.GetByIdAsync(id);
            if (smsgatewayconfig == null)
            {
                _logger.LogWarning("Item with ID {Id} not found.", id);
                    return null;
            }

            return new ItemResponse
            {
                Id = smsgatewayconfig.Id,
                GatewayName = smsgatewayconfig.GatewayName,
                GatewayUrl = smsgatewayconfig.GatewayUrl,
                Username = smsgatewayconfig.Username,
                SenderId = smsgatewayconfig.SenderId,
                UrlTemplate = smsgatewayconfig.UrlTemplate,
                CreatedAt = smsgatewayconfig.CreatedAt

            };
        }

        public async Task<ItemResponse> CreateAsync(SaveItemRequest request)
        {
            _logger.LogInformation("Creating New Sms GateWay : {Gatewayname}", request.GatewayName);

            var smsgatewayconfig = new SmsGatewayConfig
            {
                GatewayName = request.GatewayName,
                GatewayUrl = request.GatewayUrl,
                Username = request.Username,
                Password = request.Password,
                SenderId = request.SenderId,
                UrlTemplate = string.Empty,
                IsActive = true,
                CreatedAt = DateTime.UtcNow

            };

            await _repository.AddAsync(smsgatewayconfig);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Item created with ID {id}", smsgatewayconfig.Id);

            return new ItemResponse
            {
                Id = smsgatewayconfig.Id,
                GatewayName = smsgatewayconfig.GatewayName,
                GatewayUrl = smsgatewayconfig.GatewayUrl,
                Username = smsgatewayconfig.Username ?? string.Empty,
                SenderId = smsgatewayconfig.SenderId ?? string.Empty,
                UrlTemplate = smsgatewayconfig.UrlTemplate ?? string.Empty,
                CreatedAt = smsgatewayconfig.CreatedAt
            };
        }

        public async Task<bool> UpdateAsync(int id, SaveItemRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Update failed: Item with ID {Id} not found.", id);
                return false;
            }

            existing.GatewayName = request.GatewayName;
            existing.GatewayUrl = request.GatewayUrl;
            existing.Username = request.Username;
            existing.Password = request.Password;
            existing.SenderId = request.SenderId;

           _repository.Update(existing);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("Item with ID {Id} updated successfully.", id);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Delete failed: Item with ID {Id} not found.", id);
                return false;
            }

            _repository.Delete(existing);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("Item with ID {Id} deleted successfully.", id);
            return true;
        }

    }
}

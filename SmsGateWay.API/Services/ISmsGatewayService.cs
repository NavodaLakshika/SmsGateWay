using SmsGateWay.API.DTOs;

namespace SmsGateWay.API.Services;

public interface ISmsGatewayService
{
    Task<IEnumerable<ItemResponse>> GetAllAsync();
    Task<ItemResponse?> GetByIdAsync(int id);
    Task<ItemResponse> CreateAsync(SaveItemRequest request);
    Task<bool> UpdateAsync(int id, SaveItemRequest request);
    Task<bool> DeleteAsync(int id);

}
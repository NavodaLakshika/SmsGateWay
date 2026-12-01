using System.ComponentModel.DataAnnotations;

namespace SmsGateWay.API.DTOs
{
    public class SaveItemRequest
    {

        public string GatewayName { get; set; } = string.Empty;
        public string GatewayUrl { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string SenderId { get; set; } = string.Empty;
    }

    public class ItemResponse
    {
        public int Id { get; set; }
        public string GatewayName { get; set; } = string.Empty;
        public string GatewayUrl { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string SenderId { get; set; } = string.Empty;
        public string UrlTemplate { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

   


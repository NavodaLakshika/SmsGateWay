using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmsGateWay.API.Models
{
    [Table("ACC_SmsGatewayConfig")]
    public class SmsGatewayConfig
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string GatewayName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string GatewayUrl { get; set; } = string.Empty;

        
        [MaxLength(100)]
        public string Username { get; set; }

       
        [MaxLength(100)]
        public string Password { get; set; }

       
        [MaxLength(50)]
        public string SenderId { get; set; }

        
        [MaxLength(1000)]
        public string UrlTemplate { get; set; } 

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } 

        public DateTime? UpdatedAt { get; set; }
    }
}

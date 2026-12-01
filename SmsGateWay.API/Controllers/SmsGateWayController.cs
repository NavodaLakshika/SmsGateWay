using Microsoft.AspNetCore.Mvc;
using SmsGateWay.API.DTOs;
using SmsGateWay.API.Repositories;
using SmsGateWay.API.Services;

namespace SmsGateWay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SmsGateWayController : ControllerBase
    {
        private readonly ISmsGatewayService _service;
        private readonly ILogger<SmsGateWayController> _logger;

        public SmsGateWayController(ISmsGatewayService service, ILogger<SmsGateWayController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var smsgatewayconfig = await _service.GetAllAsync();
                return Ok(smsgatewayconfig);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS gateway configurations.");
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving SMS gateway configurations."
                });

            }
            
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var smsgatewayconfig = await _service.GetByIdAsync(id);
                if (smsgatewayconfig == null) return NotFound();
                return Ok(smsgatewayconfig);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS gateway configuration with ID {Id}.", id);
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving the SMS gateway configuration."
                });
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveItemRequest request)
        {
            try
            {
                _logger.LogInformation("Post /api/smsgatewayconfig called.");
                var created = await _service.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new
                {
                    success = true,
                    message = "SMS gateway configuration created successfully.",
                    data = created
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating SMS gateway configuration.");
                return StatusCode(500, new
                {
                    message = "An error occurred while creating the SMS gateway configuration.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveItemRequest request)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, request);
                if (!updated) return NotFound(new { success = false, message = "SMS gateway configuration not found." });
                return Ok(new { success = true, message = "SMS gateway configuration updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating SMS gateway configuration with ID {Id}.", id);
                return StatusCode(500, new
                {
                    message = "An error occurred while updating the SMS gateway configuration."
                });
            }
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (!deleted) return NotFound(new { success = false, message = "SMS gateway configuration not found." });
                return Ok(new { success = true, message = "SMS gateway configuration deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting SMS gateway configuration with ID {Id}.", id);
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting the SMS gateway configuration."
                });
            }
        }
    }
}

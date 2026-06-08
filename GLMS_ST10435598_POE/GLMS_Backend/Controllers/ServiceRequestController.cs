using GLMS_Backend.DTO_s;
using GLMS_Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GLMS_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ServiceRequestController : ControllerBase
    {
        private readonly IServiceRequestService _serviceRequestService;
        public ServiceRequestController(IServiceRequestService serviceRequestService)
        {
            _serviceRequestService = serviceRequestService;
        }
        [HttpGet("GetServiceRequests")]
        public async Task<ActionResult> GetServiceRequests()
        {
            try
            {
                var serviceRequests = await _serviceRequestService.GetAllServiceRequestsAsync();
                return Ok(serviceRequests);
            }
            catch (Exception ex)
            {
                return StatusCode(500,ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetServiceRequestById(int id)
        {
            try
            {
                var serviceRequest = await _serviceRequestService.GetServiceRequestByIdAsync(id);
                return Ok(serviceRequest);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("contract/{contractId}")]
        public async Task<ActionResult> GetServiceRequestsByContractId(int contractId)
        {
            try
            {
                var serviceRequests = await _serviceRequestService.GetServiceRequestByContractIdAsync(contractId);
                return Ok(serviceRequests);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateServiceRequest(ServiceRequestDto serviceRequestDto) 
        {
            try
            {
                await _serviceRequestService.InsertServiceRequestAsync(serviceRequestDto.ContractId, serviceRequestDto.Description, serviceRequestDto.CostUsd, serviceRequestDto.Status);
                return StatusCode(201, "Service request created successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex) 
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateServiceRequest(int id, ServiceRequestDto serviceRequestDto)
        {
            try
            {
                await _serviceRequestService.UpdateServiceRequestAsync(id, serviceRequestDto.Description, serviceRequestDto.CostUsd, serviceRequestDto.Status);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteServiceRequest(int id)
        {
            try
            {
                await _serviceRequestService.DeleteServiceRequestAsync(id);
                return NoContent();

            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

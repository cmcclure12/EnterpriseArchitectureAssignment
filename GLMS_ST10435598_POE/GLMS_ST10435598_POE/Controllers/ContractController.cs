using GLMS_ST10435598_POE.DTO_s;
using GLMS_ST10435598_POE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace GLMS_ST10435598_POE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractController : ControllerBase
    {
        private readonly IContractService _contractService;

        public ContractController(IContractService contractService)
        {
            _contractService = contractService;
        }

        [HttpGet("GetContracts")] 
        public async Task<ActionResult> GetContracts([FromQuery]DateOnly? startDate, [FromQuery]DateOnly? endDate, [FromQuery]string? status) 
        {
            try
            {
                var contracts = await _contractService.GetContractsByFilterAsync(startDate, endDate, status);
                return Ok(contracts);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetActiveContracts")]
        public async Task<ActionResult> GetActiveContracts()
        {
            try
            {
                var activeContracts = await _contractService.GetActiveContractsAsync();
                return Ok(activeContracts);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetContractById(int id)
        {
            try
            {
                var contract = await _contractService.GetContractByContractIdAsync(id);
                return Ok(contract);
            }
            catch (InvalidOperationException ex) 
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateContract([FromForm]ContractDto contractDto, IFormFile file) 
        {
            try
            {
                 await _contractService.InsertContractAsync(contractDto.ClientId, contractDto.StartDate, contractDto.EndDate, contractDto.ServiceLevel, file);
                return Ok("Contract created successfully.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch(InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateContract(int id, ContractDto contractDto)
        {
            try
            {
                await _contractService.UpdateContractAsync(id, contractDto.ClientId, contractDto.StartDate, contractDto.EndDate, contractDto.ServiceLevel);
                return Ok("Contract updated successfully.");

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult> UpdateContractStatus(int id, ContractDto contractDto) 
        {
            try
            {
                await _contractService.UpdateContractStatusAsync(id, contractDto.Status);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("DeleteContract/{id}")]
        public async Task<ActionResult> DeleteContract(int id) 
        {
            try
            {
                await _contractService.DeleteContractAsync(id);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }


    }
}

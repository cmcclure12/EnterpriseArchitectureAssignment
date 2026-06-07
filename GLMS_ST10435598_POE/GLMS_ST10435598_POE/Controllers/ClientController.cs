using GLMS_ST10435598_POE.Models;
using GLMS_ST10435598_POE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GLMS_ST10435598_POE.DTO_s;

namespace GLMS_ST10435598_POE.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService) 
        {
            _clientService = clientService;

        }

        [HttpGet("GetAllClients")]
        public async Task<ActionResult<List<Client>>> GetAllClients() 
        {
            try
            {
                var clients = await _clientService.GetAllClientsAsync();
                return Ok(clients);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetClientById(int id) 
        {
            try
            {
                var client = await _clientService.GetClientByIdAsync(id);
                return Ok(client);
            }
            catch (InvalidOperationException ex) 
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> InsertClient(ClientDto clientDto) 
        {
            try
            {
                var newClient = await _clientService.InsertClientAsync(clientDto.FirstName, clientDto.LastName, clientDto.PhoneNumber, clientDto.Email, clientDto.Region);
                return Ok("Client inserted successfully.");

            }
            catch (ArgumentException ex) 
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateClient(int id, ClientDto clientDto) 
        {
            try
            {
                await _clientService.UpdateClientAsync(id, clientDto.FirstName, clientDto.LastName, clientDto.PhoneNumber, clientDto.Email, clientDto.Region);
                return Ok();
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

        [HttpDelete("DeleteClient/{id}")]
        public async Task<ActionResult> DeleteClient(int id)
        {
            try
            {
                await _clientService.DeleteClientAsync(id);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

    }
}

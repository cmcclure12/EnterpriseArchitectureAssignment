using GLMS_ST10435598_POE.Models;

namespace GLMS_ST10435598_POE.Services
{
    public interface IClientService
    {
            Task<List<Client>> GetAllClientsAsync();
            Task<Client?> GetClientByIdAsync(int clientId);
            Task <Client> InsertClientAsync(string firstName, string lastName, string phoneNumber, string email, string region);
            Task DeleteClientAsync(int clientId);
            Task UpdateClientAsync(int clientId, string firstName, string lastName, string phoneNumber, string email, string region);
            
    }
}

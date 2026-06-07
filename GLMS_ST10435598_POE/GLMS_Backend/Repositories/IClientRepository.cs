using GLMS_Backend.Models;

namespace GLMS_Backend.Repositories
{
    public interface IClientRepository
    {
        Task<List<Client>> GetAllClientsAsync();
        Task<Client?> GetClientByIdAsync(int clientId);
        Task InsertClientAsync(Client client);
        Task DeleteClientAsync(int clientId);
        Task UpdateClientAsync(Client client);
        Task<bool> ClientExistsAsync(int clientId);

    }
}

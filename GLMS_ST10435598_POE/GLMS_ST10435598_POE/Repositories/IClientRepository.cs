using GLMS_ST10435598_POE.Models;

namespace GLMS_ST10435598_POE.Repositories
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

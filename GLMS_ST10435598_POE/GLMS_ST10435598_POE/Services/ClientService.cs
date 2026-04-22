using GLMS_ST10435598_POE.Models;
using GLMS_ST10435598_POE.Repositories;

namespace GLMS_ST10435598_POE.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;
        private readonly IContractRepository _contractRepository;
        public ClientService(IClientRepository clientRepository, IContractRepository contractRepository)
        {
            _clientRepository = clientRepository;
            _contractRepository = contractRepository;
        }
        // Getting clients by different parameters
        public async Task<List<Client>> GetAllClientsAsync()
        {
            return await _clientRepository.GetAllClientsAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("Client ID cannot beless than 0.");
            }
            var client = await _clientRepository.GetClientByIdAsync(id);
            if (client == null)
            {
                throw new InvalidOperationException($"Client with ID {id} not found.");
            }
            return client;
        }
        // Inserting, updating and deleting clients
        public async Task<Client> InsertClientAsync(string firstName, string lastName, string phoneNumber, string email, string region)
        {
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(region))
            {
                throw new ArgumentException("All client details must be provided.");
            }

            if (firstName.Length > 50 || lastName.Length > 50)
            {
                throw new ArgumentException("First name and last name cannot exceed 50 characters.");
            }

            if (phoneNumber.Length > 50 || email.Length > 50)
            {
                throw new ArgumentException("Phone number and email cannot exceed 50 characters.");
            }
            if (region.Length > 50)
            {
                throw new ArgumentException("Region cannot exceed 50 characters.");
            }

            Client newClient = new Client
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Email = email,
                Region = region
            };
            await _clientRepository.InsertClientAsync(newClient);
            return newClient;
        }

        public async Task DeleteClientAsync(int clientId)
        {
            var clientExists = await _clientRepository.ClientExistsAsync(clientId);
            if (!clientExists)
            {
                throw new InvalidOperationException($"Client with ID {clientId} not found.");
            }
            var associatedContracts = await _contractRepository.GetContractsByClientIdAsync(clientId);
            if (associatedContracts.Any())
            {
                throw new InvalidOperationException($"Cannot delete client with ID {clientId} because they have associated contracts.");
            }
            else 
            {
                await _clientRepository.DeleteClientAsync(clientId);
            }


        }

        public async Task UpdateClientAsync(int clientId, string firstName, string lastName, string phoneNumber, string email, string region)
        {


            var clientToUpdate = await _clientRepository.GetClientByIdAsync(clientId);
            if (clientToUpdate == null)
            {
                throw new InvalidOperationException($"Client with ID {clientId} not found.");
            }
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(region))
            {
                throw new ArgumentException("All client details must be provided.");
            }
            if (firstName.Length > 50 || lastName.Length > 50)
            {
                throw new ArgumentException("First name and last name cannot exceed 50 characters.");
            }
            if (phoneNumber.Length > 50 || email.Length > 50)
            {
                throw new ArgumentException("Phone number and email cannot exceed 50 characters.");
            }
            if (region.Length > 50)
            {
                throw new ArgumentException("Region cannot exceed 50 characters.");
            }
            clientToUpdate.FirstName = firstName;
            clientToUpdate.LastName = lastName;
            clientToUpdate.PhoneNumber = phoneNumber;
            clientToUpdate.Email = email;
            clientToUpdate.Region = region;
            await _clientRepository.UpdateClientAsync(clientToUpdate);

        }
    }
}

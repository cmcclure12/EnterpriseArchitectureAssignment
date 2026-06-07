using GLMS_Backend.Data;
using GLMS_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS_Backend.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private ApplicationDbContext _context;
        public ClientRepository(ApplicationDbContext context) 
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            return await _context.Clients.ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int id) 
        {
            return await _context.Clients.FindAsync(id);

        }

        public async Task InsertClientAsync(Client client) 
        {
            await _context.Clients.AddAsync(client);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteClientAsync(int id) 
        {
            var clientToDelete = await _context.Clients.FindAsync(id);
            if (clientToDelete != null) 
            {
                 _context.Clients.Remove(clientToDelete);
                 await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateClientAsync(Client client) 
        {
             _context.Clients.Update(client);
             await _context.SaveChangesAsync();
        }

        public async Task<bool> ClientExistsAsync(int clientId)
        {
            return await _context.Clients.AnyAsync(c => c.Id == clientId);
        }


    }
}

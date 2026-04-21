using GLMS_ST10435598_POE.Data;
using GLMS_ST10435598_POE.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS_ST10435598_POE.Repositories
{
    public class ContractRepository:IContractRepository
    {
        private ApplicationDbContext _context;
        public ContractRepository(ApplicationDbContext context) 
        {
            _context = context;
        }

        public async Task<List<Contract>> GetAllContractsAsync()
        {
            return await _context.Contracts.ToListAsync();
        }

        public async Task<Contract> GetContractByIdAsync(int contractId) 
        {
            return await _context.Contracts.FindAsync(contractId);
        }

        public async Task<List<Contract>> GetContractsByDateAsync(DateOnly? startDate, DateOnly? endDate) 
        {
            return await _context.Contracts.Where(c => c.StartDate >= startDate && c.EndDate <= endDate).ToListAsync();
        }

        public async Task<List<Contract>> GetContractsByStatusAsync(string? status) 
        {
            return await _context.Contracts.Where(c=> c.Status == status).ToListAsync();
        }

        public async Task<List<Contract>> GetContractsByFilterAsync(DateOnly? startDate, DateOnly? endDate, string? status) 
        {
            if (startDate == null && endDate == null && string.IsNullOrEmpty(status))
            {
                return await GetAllContractsAsync();
            }
            if (string.IsNullOrEmpty(status))
            {
                return await GetContractsByDateAsync(startDate, endDate);
            }
            if (startDate == null || endDate == null)
            {
                return await GetContractsByStatusAsync(status);
            }
            else 
            {
                return await _context.Contracts.Where(c => c.StartDate >= startDate && c.EndDate <= endDate && c.Status == status).ToListAsync();
            }
        }

        public async Task InsertContractAsync(Contract contract)
        {
            await _context.Contracts.AddAsync(contract);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteContractAsync(int id)
        {
            var contractToDelete = await _context.Contracts.FindAsync(id);
            if (contractToDelete != null)
            {
                _context.Contracts.Remove(contractToDelete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateContractAsync(Contract contract)
        {
            _context.Contracts.Update(contract);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ContractExistsAsync(int contractId)
        {
            return await _context.Contracts.AnyAsync(c => c.Id == contractId);
        }

        public async Task UpdateStatusAsync(int id, string newStatus) 
        {
            var contractToUpdate = await _context.Contracts.FindAsync(id);
            if (contractToUpdate != null) 
            {
                contractToUpdate.Status = newStatus;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Contract>> GetContractsByClientIdAsync(int clientId)
        {
            return await _context.Contracts.Where(c => c.ClientId == clientId).ToListAsync();
        }


    }
}


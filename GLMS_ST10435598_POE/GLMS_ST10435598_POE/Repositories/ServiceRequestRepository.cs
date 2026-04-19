using GLMS_ST10435598_POE.Data;
using GLMS_ST10435598_POE.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS_ST10435598_POE.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private ApplicationDbContext _context;
        public ServiceRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ServiceRequest>> GetAllServiceRequestsAsync()
        {
            return await _context.ServiceRequests.ToListAsync();
        }

        public async Task<ServiceRequest?> GetServiceRequestByIdAsync(int serviceRequestId)
        {
            return await _context.ServiceRequests.FindAsync(serviceRequestId);
        }

        public async Task<List<ServiceRequest>> GetServiceRequestByContractIdAsync(int contractId)
        {
            return await _context.ServiceRequests.Where(s => s.ContractId == contractId).ToListAsync();
        }

        public async Task InsertServiceRequestAsync(ServiceRequest serviceRequest)
        {
            await _context.ServiceRequests.AddAsync(serviceRequest);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteServiceRequestAsync(int serviceRequestId)
        {
            var serviceRequestToDelete = await _context.ServiceRequests.FindAsync(serviceRequestId);
            if (serviceRequestToDelete != null)
            {
                _context.ServiceRequests.Remove(serviceRequestToDelete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateServiceRequestAsync(ServiceRequest serviceRequest)
        {
            _context.ServiceRequests.Update(serviceRequest);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ServiceRequestExistsAsync(int serviceRequestId)
        {
            return await _context.ServiceRequests.AnyAsync(s => s.Id == serviceRequestId);
        }
    }
}



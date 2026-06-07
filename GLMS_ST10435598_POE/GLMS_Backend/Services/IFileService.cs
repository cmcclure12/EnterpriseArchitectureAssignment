using Microsoft.AspNetCore.Components.Forms;

namespace GLMS_Backend.Services
{
    public interface IFileService
    {
        Task<string> SaveContractFile(IFormFile contractPDF, int contractId);
        Task DeleteContractFile(string contractPdfPath);
        Task<string> GetContractPdfPath(string contractPdfPath);
    }
}

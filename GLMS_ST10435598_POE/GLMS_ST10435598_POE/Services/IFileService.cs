using Microsoft.AspNetCore.Components.Forms;

namespace GLMS_ST10435598_POE.Services
{
    public interface IFileService
    {
        Task<string> SaveContractFile(IBrowserFile contractPDF, int contractId);
        Task DeleteContractFile(string contractPdfPath);
        Task<string> GetContractPdfPath(string contractPdfPath);
    }
}

using Microsoft.AspNetCore.Components.Forms;
using System.Runtime.CompilerServices;

namespace GLMS_ST10435598_POE.Services
{
    public class FileService: IFileService
    {
        private readonly IWebHostEnvironment _environment;
        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveContractFile(IFormFile contractPDF, int contractId) 
        {
            if (contractPDF == null)
            {
                throw new ArgumentException("Please upload a contract");

            }

            var uploadDirectory = Path.Combine(_environment.WebRootPath, "Uploads");

            if(!Directory.Exists(uploadDirectory)) 
            {
                Directory.CreateDirectory(uploadDirectory);
            }

            string contractExtension = Path.GetExtension(contractPDF.FileName);
            const string allowedContractExtension = ".pdf";

            if (contractExtension.ToLower() != allowedContractExtension) 
            {
                throw new ArgumentException("Only PDF files are allowed.");
            }
            // reference: https://ravindradevrani.medium.com/upload-files-in-blazor-server-04dc5c7776b9
            //var maxFileSize = 20 * 1024 * 1024; // 20 MB
            var uniqueFileName = $"Contract_{contractId}_{Guid.NewGuid()}{contractExtension}";
            var filePath = Path.Combine(uploadDirectory, uniqueFileName);
            await using var fileStream = new FileStream(filePath, FileMode.Create);
            await contractPDF.OpenReadStream().CopyToAsync(fileStream);
            return uniqueFileName;
        }

        public async Task DeleteContractFile(string contractPdfPath) 
        {
            if (string.IsNullOrEmpty(contractPdfPath)) 
            {
                return;
            }
            var fullContractPath  =  await GetContractPdfPath(contractPdfPath);
            if(File.Exists(fullContractPath))
            {
                File.Delete(fullContractPath);
            }
            //else 
            //{
            //    throw new FileNotFoundException("Contract PDF not found.", fullContractPath);
            //}
        }

        public async Task<string> GetContractPdfPath(string contractPdfPath) 
        {
            if (string.IsNullOrEmpty(contractPdfPath))
            {
                throw new ArgumentException("Invalid contract PDF path.");
            }

            var filePath = Path.Combine(_environment.WebRootPath, "Uploads", contractPdfPath);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Contract PDF not found.", filePath);
            }

            return filePath;
        }
    }
}

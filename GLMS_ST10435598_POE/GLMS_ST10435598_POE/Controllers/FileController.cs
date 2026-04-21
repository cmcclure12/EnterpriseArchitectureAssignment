using GLMS_ST10435598_POE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GLMS_ST10435598_POE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly IContractService _contractService;

        public FileController(IFileService fileService, IContractService contractService)
        {
            _fileService = fileService;
            _contractService = contractService;
        }

        [HttpGet("download/{contractId}")]
        public async Task<ActionResult> DownloadFile(int contractId) 
        {
            try
            {
                var contract = await _contractService.GetContractByContractIdAsync(contractId);
                var fullPath = await _fileService.GetContractPdfPath(contract.ContractPath);
                return PhysicalFile(fullPath, "application/pdf", Path.GetFileName(fullPath));
            }
            catch(FileNotFoundException ex) 
            {
                return NotFound(ex.Message);
            }

        }
    }
}

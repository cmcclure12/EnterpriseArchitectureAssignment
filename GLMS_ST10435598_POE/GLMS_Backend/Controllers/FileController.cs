using GLMS_Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GLMS_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FileController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly IContractService _contractService;

        public FileController(IFileService fileService, IContractService contractService)
        {
            _fileService = fileService;
            _contractService = contractService;
        }

        [HttpGet("DownloadFile/{id}")]
        public async Task<ActionResult> DownloadFile(int id) 
        {
            try
            {
                var contract = await _contractService.GetContractByContractIdAsync(id);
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

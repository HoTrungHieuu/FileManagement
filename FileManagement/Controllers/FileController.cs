using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.IService;

namespace FileManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileService service;
        public FileController(IFileService service)
        {
            this.service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetFile(string rootPath)
        {
            try
            {
                var result = service.GetDirection(rootPath);
                StatusResult statusResult = new StatusResult();
                return statusResult.Result(result);
            }
            catch
            {
                return StatusCode(501);
            }
        }
        [HttpGet("file/search")]
        public async Task<IActionResult> SearchFile(string? name, string? extention)
        {
            var result = service.SearchFile(name,extention);
            StatusResult statusResult = new StatusResult();
            return statusResult.Result(result);
        }
        [HttpPut("file/copy")]
        public async Task<IActionResult> CopyFile(string id, string destinationFolder)
        {
            var result = service.Copy(id,destinationFolder);
            StatusResult statusResult = new StatusResult();
            return statusResult.Result(result);
        }
        [HttpPut("file/move")]
        public async Task<IActionResult> MoveFile(string id, string destinationFolder)
        {
            var result = service.Move(id, destinationFolder);
            StatusResult statusResult = new StatusResult();
            return statusResult.Result(result);
        }
        [HttpDelete("file/delete")]
        public async Task<IActionResult> DeleteFile(string id)
        {
            var result = service.Delete(id);
            StatusResult statusResult = new StatusResult();
            return statusResult.Result(result);
        }

    }
}

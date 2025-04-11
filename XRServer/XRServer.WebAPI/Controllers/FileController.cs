using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using XRServer.WebAPI.Models;

namespace XRServer.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private const string UploadFolderName = "uploads";

        public FileController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello World");
        }

        [HttpGet]
        [Route("{fileName}")]
        public IActionResult Get([FromRoute] string fileName)
        {
            string path = Path.Combine(_environment.ContentRootPath, UploadFolderName);
            string filePath = Path.Combine(path, fileName);

            if (!System.IO.File.Exists(filePath)) return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/octet-stream", fileName);
        }

        [HttpPost]
        [Route("upload")]
        public async Task<IActionResult> Upload([FromForm] FileUpload fileUpload)
        {
            if (fileUpload.File.Length > 0)
            {
                string path = Path.Combine(_environment.ContentRootPath, UploadFolderName);

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                string filePath = Path.Combine(path, fileUpload.File.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await fileUpload.File.CopyToAsync(stream);
                }

                return Ok(new { filePath });
            }

            return BadRequest("File upload failed.");
        }
    }
}

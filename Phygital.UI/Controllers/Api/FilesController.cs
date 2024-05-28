using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.UI.Models;


namespace Phygital.UI.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly ICloudManager _cloudStorageManager;

    public FilesController(ICloudManager cloudStorageManager)
    {
        _cloudStorageManager = cloudStorageManager;
    }

    [HttpPost]
    public ActionResult UploadLogo([FromForm] SubPlatformStyleViewModel file) 
    {
        if (file == null)
        {
            return BadRequest("No file was uploaded.");
        }
        
        using var memoryStream = new MemoryStream();
        var image = file.Image;
        image.CopyTo(memoryStream);
        var url = _cloudStorageManager.UploadFileToBucket(memoryStream, image.FileName, image.ContentType);
        _cloudStorageManager.StoreMediaLink(url);
        return Ok(new { url });
    }

    [HttpPost("UploadReaction")]
    public ActionResult UploadReaction([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file was uploaded.");
        }

        try
        {
            using var memoryStream = new MemoryStream();
            file.CopyTo(memoryStream);
            var url = _cloudStorageManager.UploadFileToBucket(memoryStream, file.FileName, file.ContentType);
            _cloudStorageManager.StoreMediaLink(url);
            return Ok(new { url });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}

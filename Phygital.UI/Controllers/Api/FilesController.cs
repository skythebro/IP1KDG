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
    public ActionResult UploadFile(SubPlatformStyleViewModel file) 
    {
        if (file == null)
        {
            return BadRequest("No file was uploaded.");
        }
        
        using var memoryStream = new MemoryStream();
        var image = file.Image;
        image.CopyTo(memoryStream);
        //file.CopyTo(memoryStream);
        var url = _cloudStorageManager.UploadFileToBucket(memoryStream, image.FileName, image.ContentType);
        _cloudStorageManager.StoreMediaLink(url);
        return Ok(new { url });
    }
}
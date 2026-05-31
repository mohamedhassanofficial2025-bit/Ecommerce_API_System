using EcommerceSystem.BLL;
using EcommerceSystem.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        /*--------------------------------------------------*/

        private readonly IImageManager _imageManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        /*--------------------------------------------------*/

        public ImageController(IImageManager imageManager, IWebHostEnvironment webHostEnvironment)
        {
            _imageManager = imageManager;
            _webHostEnvironment = webHostEnvironment;
        }

        /*--------------------------------------------------*/
        [HttpPost]
        [Route("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<GeneralResult<ImageUploadResultDTO>>> UploadAsync([FromForm] ImageUploadDTO image) {

            if (image?.File == null || image.File.Length == 0)
            {
                return BadRequest(GeneralResult<ImageUploadResultDTO>.NotFound("No file uploaded."));
            }

            var host = Request.Host.Value;
            var schema = Request.Scheme;
            var basePath = _webHostEnvironment.ContentRootPath;

            var result = await _imageManager.UploadImageAysnc(image, basePath, schema, host);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

    }
}

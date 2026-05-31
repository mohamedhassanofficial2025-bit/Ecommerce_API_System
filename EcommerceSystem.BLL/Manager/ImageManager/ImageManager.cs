using EcommerceSystem.BLL;
using EcommerceSystem.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class ImageManager : IImageManager
    {
        //-> Upload the image in static folder then send url to user

        public async Task<GeneralResult<ImageUploadResultDTO>> UploadImageAysnc(ImageUploadDTO imageUploadDto,string basePath, string? schema, string? host)
        {
            //check schema or host
            // host and schema must be present
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(schema))
            {
                return GeneralResult<ImageUploadResultDTO>.NotFound("host or schema is Missing!");
            }

            var file = imageUploadDto?.File;
            if (file == null || file.Length == 0)
            {
                return GeneralResult<ImageUploadResultDTO>.NotFound("Invalid file.");
            }

            var fileExtension = Path.GetExtension(file.FileName);
            var cleanName = Path.GetFileNameWithoutExtension(file.FileName);

            var fileName = $"{cleanName}-{Guid.NewGuid()}{fileExtension}";
            var PathDirectory = Path.Combine(basePath, "Files");
            if (!Directory.Exists(PathDirectory))
            {
                Directory.CreateDirectory(PathDirectory);
            }
            var fileFullPath = Path.Combine(PathDirectory, fileName);

            await using (var stream = new FileStream(fileFullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var url = $"{schema}://{host}/Files/{fileName}";
            ImageUploadResultDTO result = new ImageUploadResultDTO(url);
            return GeneralResult<ImageUploadResultDTO>.IsSucces("success", result);
        }
    }
}

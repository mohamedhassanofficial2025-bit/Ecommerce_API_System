using EcommerceSystem.BLL;
using EcommerceSystem.Result;

namespace EcommerceSystem.BLL
{
    public interface IImageManager
    {
        Task<GeneralResult<ImageUploadResultDTO>> UploadImageAysnc(ImageUploadDTO imageUploadDto, string basePath, string? schema, string? host);
    }
}
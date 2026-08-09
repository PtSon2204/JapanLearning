using JapanLearning.Application.Interfaces;

namespace JapanLearning.Infastructure.ExternalServices.Cloudinary
{
    public class CloudinaryStorageService : IFileStorageService
    {
        public Task<bool> DeleteAsync(string publicId, CancellationToken ct = default) => throw new NotImplementedException();
        public string GetSecureUrl(string publicId) => throw new NotImplementedException();
        public Task<string> UploadAudioAsync(Stream stream, string fileName, string folder, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<string> UploadImageAsync(Stream stream, string fileName, string folder, CancellationToken ct = default) => throw new NotImplementedException();
    }
}

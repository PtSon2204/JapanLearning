namespace JapanLearning.Application.Interfaces
{
    public interface IFileStorageService
    {
        /// <summary>Upload ảnh/tài liệu lên Cloudinary</summary>
        Task<string> UploadImageAsync(Stream stream, string fileName, string folder, CancellationToken ct = default);

        /// <summary>Upload file audio (dùng cho bài thi nghe / thi nói)</summary>
        Task<string> UploadAudioAsync(Stream stream, string fileName, string folder, CancellationToken ct = default);

        /// <summary>Xoá file theo publicId trên Cloudinary</summary>
        Task<bool> DeleteAsync(string publicId, CancellationToken ct = default);

        /// <summary>Lấy URL có chữ ký tạm thời (secure URL)</summary>
        string GetSecureUrl(string publicId);
    }
}

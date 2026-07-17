using GymManagement.BLL.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace GymManagement.BLL.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png"};
        private readonly ILogger<AttachmentService> _logger;
        private IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public bool Delete(string fileName, string FolderName)
        {
            var fullPath = Path.Combine(_env.ContentRootPath, FolderName, fileName);
            try
            {
                if (!File.Exists(fileName)) return false;

                File.Delete(fullPath);
                return true;
            } catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting file: {fileName}");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;
            var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            if (!File.Exists(fullPath)) return null;

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            var extension = Path.GetExtension(fileName).ToLower();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"  //Binary Data
            };
            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string FolderName, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            if (fileStream.Length > _maxFileSize)
            {
                _logger.LogError($"File Rejected: {fileName} {fileStream.Length} exceeds the maximum allowed size of {_maxFileSize} bytes.");
                return null;
            }
            var extention = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extention) || !_allowedExtensions.Contains(extention))
            {
                _logger.LogError($"File Rejected: {fileName} extention {extention} has an invalid extension. Allowed extensions are: {string.Join(", ", _allowedExtensions)}.");
                return null;
            }

            var uploadsFolder = Path.Combine(_env.ContentRootPath, FolderName);
            Directory.CreateDirectory(uploadsFolder); // Ensure the folder exists

            var storedFileName = $"{Guid.NewGuid()}{fileName}";
            var filePath = Path.Combine(uploadsFolder, storedFileName);

            try
            {
                using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);

                await fileStream.CopyToAsync(fs, ct);

                return storedFileName;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while uploading file: {storedFileName}");
                return null;
            }
        }
    }
}

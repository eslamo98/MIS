using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MIS.Common.Services
{
    public interface IFileUploadService
    {
        Task<string> UploadFileAsync(IFormFile file, string folder, List<string> allowedExtensions = null, long maxSizeInBytes = 10485760);
        Task<List<string>> UploadMultipleFilesAsync(IFormFileCollection files, string folder, List<string> allowedExtensions = null, long maxSizeInBytes = 10485760);
        Task<string> ReplaceFileAsync(IFormFile newFile, string oldFilePath, string folder, List<string> allowedExtensions = null);
        Task<bool> DeleteFileAsync(string filePath);
        Task<bool> FileExistsAsync(string filePath);
        string GetFileExtension(string fileName);
        string GenerateUniqueFileName(string originalFileName);
        long GetFileSize(IFormFile file);
        bool IsValidFileExtension(string fileName, List<string> allowedExtensions);
        bool IsValidFileSize(long fileSize, long maxSizeInBytes);
        Task<byte[]> ReadFileAsync(string filePath);
        Task<string> SaveBase64FileAsync(string base64String, string folder, string fileName);
        Task<string> HandleImageAsync(MIS.Common.Models.FilePayload payload, string currentUrl, string folder);
    }

    public class FileUploadService : IFileUploadService
    {
        private readonly ILogger<FileUploadService> _logger;
        private readonly string _rootPath;

        public FileUploadService(ILogger<FileUploadService> logger, string rootPath = "wwwroot")
        {
            _logger = logger;
            _rootPath = rootPath;

            // Ensure root directory exists
            if (!Directory.Exists(_rootPath))
            {
                Directory.CreateDirectory(_rootPath);
            }
        }

        public async Task<string> UploadFileAsync(
            IFormFile file,
            string folder,
            List<string> allowedExtensions = null,
            long maxSizeInBytes = 10485760) // 10MB default
        {
            try
            {
                if (file == null || file.Length == 0)
                    throw new ArgumentException("File is empty or null");

                // Validate file extension
                if (allowedExtensions != null && !IsValidFileExtension(file.FileName, allowedExtensions))
                    throw new ArgumentException($"File extension not allowed. Allowed: {string.Join(", ", allowedExtensions)}");

                // Validate file size
                if (!IsValidFileSize(file.Length, maxSizeInBytes))
                    throw new ArgumentException($"File size exceeds maximum allowed size of {maxSizeInBytes / 1024 / 1024}MB");

                // Generate unique file name
                var fileName = GenerateUniqueFileName(file.FileName);
                var folderPath = Path.Combine(_rootPath, folder);

                // Create folder if it doesn't exist
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var filePath = Path.Combine(folderPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation($"File uploaded successfully: {filePath}");

                // Return relative path
                return Path.Combine(folder, fileName).Replace("\\", "/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                throw;
            }
        }

        public async Task<List<string>> UploadMultipleFilesAsync(
            IFormFileCollection files,
            string folder,
            List<string> allowedExtensions = null,
            long maxSizeInBytes = 10485760)
        {
            var uploadedFiles = new List<string>();

            foreach (var file in files)
            {
                try
                {
                    var filePath = await UploadFileAsync(file, folder, allowedExtensions, maxSizeInBytes);
                    uploadedFiles.Add(filePath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error uploading file: {file.FileName}");
                    // Continue with other files
                }
            }

            return uploadedFiles;
        }

        public async Task<string> ReplaceFileAsync(
            IFormFile newFile,
            string oldFilePath,
            string folder,
            List<string> allowedExtensions = null)
        {
            try
            {
                // Delete old file if it exists
                if (!string.IsNullOrEmpty(oldFilePath))
                {
                    await DeleteFileAsync(oldFilePath);
                }

                // Upload new file
                return await UploadFileAsync(newFile, folder, allowedExtensions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error replacing file");
                throw;
            }
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    return false;

                var fullPath = Path.Combine(_rootPath, filePath);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation($"File deleted: {fullPath}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting file: {filePath}");
                return false;
            }
        }

        public Task<bool> FileExistsAsync(string filePath)
        {
            var fullPath = Path.Combine(_rootPath, filePath);
            return Task.FromResult(File.Exists(fullPath));
        }

        public string GetFileExtension(string fileName)
        {
            return Path.GetExtension(fileName)?.ToLowerInvariant();
        }

        public string GenerateUniqueFileName(string originalFileName)
        {
            var extension = GetFileExtension(originalFileName);
            var uniqueName = $"{Guid.NewGuid()}{extension}";
            return uniqueName;
        }

        public long GetFileSize(IFormFile file)
        {
            return file?.Length ?? 0;
        }

        public bool IsValidFileExtension(string fileName, List<string> allowedExtensions)
        {
            if (allowedExtensions == null || !allowedExtensions.Any())
                return true;

            var extension = GetFileExtension(fileName);
            return allowedExtensions.Any(ext => ext.Equals(extension, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsValidFileSize(long fileSize, long maxSizeInBytes)
        {
            return fileSize > 0 && fileSize <= maxSizeInBytes;
        }

        public async Task<byte[]> ReadFileAsync(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_rootPath, filePath);

                if (!File.Exists(fullPath))
                    throw new FileNotFoundException($"File not found: {filePath}");

                return await File.ReadAllBytesAsync(fullPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error reading file: {filePath}");
                throw;
            }
        }

        public async Task<string> SaveBase64FileAsync(string base64String, string folder, string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(base64String))
                    throw new ArgumentException("Base64 string is empty");

                // Remove data URL scheme if present
                if (base64String.Contains(","))
                {
                    base64String = base64String.Split(',')[1];
                }

                var bytes = Convert.FromBase64String(base64String);
                var folderPath = Path.Combine(_rootPath, folder);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var uniqueFileName = GenerateUniqueFileName(fileName);
                var filePath = Path.Combine(folderPath, uniqueFileName);

                await File.WriteAllBytesAsync(filePath, bytes);

                _logger.LogInformation($"Base64 file saved: {filePath}");

                return Path.Combine(folder, uniqueFileName).Replace("\\", "/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving base64 file");
                throw;
            }
        }

        public async Task<string> HandleImageAsync(MIS.Common.Models.FilePayload payload, string currentUrl, string folder)
        {
            if (payload == null) return currentUrl;

            switch (payload.State)
            {
                case MIS.Common.Models.FileState.Added:
                case MIS.Common.Models.FileState.Modified:
                    // If modified, delete old one
                    if (payload.State == MIS.Common.Models.FileState.Modified && !string.IsNullOrEmpty(currentUrl))
                    {
                        await DeleteFileAsync(currentUrl);
                    }
                    // Save new one
                    return await SaveBase64FileAsync(payload.Base64, folder, payload.Filename);

                case MIS.Common.Models.FileState.Deleted:
                    if (!string.IsNullOrEmpty(currentUrl))
                    {
                        await DeleteFileAsync(currentUrl);
                    }
                    return null;

                case MIS.Common.Models.FileState.Attached:
                default:
                    return currentUrl;
            }
        }
    }
}
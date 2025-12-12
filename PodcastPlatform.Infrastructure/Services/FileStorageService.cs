using System;
using System.IO;
using System.Threading.Tasks;

namespace PodcastPlatform.Infrastructure.Services
{
    public class FileStorageService
    {
        private readonly string _baseStoragePath;
        private readonly string _audioPath;
        private readonly string _imagesPath;
        private readonly string _tempPath;

        public FileStorageService(string baseStoragePath = null)
        {
            _baseStoragePath = baseStoragePath ??
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Storage");

            _audioPath = Path.Combine(_baseStoragePath, "Audio");
            _imagesPath = Path.Combine(_baseStoragePath, "Images");
            _tempPath = Path.Combine(_baseStoragePath, "Temp");

            EnsureDirectoriesExist();
        }

        private void EnsureDirectoriesExist()
        {
            Directory.CreateDirectory(_baseStoragePath);
            Directory.CreateDirectory(_audioPath);
            Directory.CreateDirectory(_imagesPath);
            Directory.CreateDirectory(_tempPath);
        }

        #region Audio Files

        public async Task<string> SaveAudioFileAsync(string sourcePath, int podcastId, int episodeId)
        {
            if (!File.Exists(sourcePath))
            {
                throw new FileNotFoundException("Исходный файл не найден", sourcePath);
            }

            string podcastFolder = Path.Combine(_audioPath, $"podcast_{podcastId}");
            Directory.CreateDirectory(podcastFolder);

            string extension = Path.GetExtension(sourcePath);
            string fileName = $"episode_{episodeId}_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";
            string destinationPath = Path.Combine(podcastFolder, fileName);

            await Task.Run(() => File.Copy(sourcePath, destinationPath, overwrite: true));

            return destinationPath;
        }

        public bool DeleteAudioFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления файла: {ex.Message}");
                return false;
            }
        }

        public long GetFileSize(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return 0;
            }

            var fileInfo = new FileInfo(filePath);
            return fileInfo.Length;
        }

        #endregion

        #region Image Files

        public async Task<string> SaveCoverImageAsync(byte[] imageData, int podcastId, string extension = ".jpg")
        {
            string podcastFolder = Path.Combine(_imagesPath, $"podcast_{podcastId}");
            Directory.CreateDirectory(podcastFolder);

            string fileName = $"cover_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";
            string destinationPath = Path.Combine(podcastFolder, fileName);

            await File.WriteAllBytesAsync(destinationPath, imageData);

            return destinationPath;
        }

        public bool DeleteImage(string filePath)
        {
            return DeleteAudioFile(filePath);
        }

        #endregion

        #region Temp Files

        public async Task<string> SaveTempFileAsync(string sourcePath)
        {
            if (!File.Exists(sourcePath))
            {
                throw new FileNotFoundException("Исходный файл не найден", sourcePath);
            }

            string extension = Path.GetExtension(sourcePath);
            string fileName = $"temp_{Guid.NewGuid()}{extension}";
            string destinationPath = Path.Combine(_tempPath, fileName);

            await Task.Run(() => File.Copy(sourcePath, destinationPath));

            return destinationPath;
        }

        public int CleanupTempFiles(int olderThanDays = 7)
        {
            int deletedCount = 0;
            var tempFiles = Directory.GetFiles(_tempPath);
            var threshold = DateTime.Now.AddDays(-olderThanDays);

            foreach (var file in tempFiles)
            {
                var fileInfo = new FileInfo(file);
                if (fileInfo.LastWriteTime < threshold)
                {
                    try
                    {
                        File.Delete(file);
                        deletedCount++;
                    }
                    catch
                    {
                        
                    }
                }
            }

            return deletedCount;
        }

        #endregion

        #region Storage Info

        public long GetTotalStorageSize()
        {
            return GetDirectorySize(_baseStoragePath);
        }

        private long GetDirectorySize(string path)
        {
            if (!Directory.Exists(path))
            {
                return 0;
            }

            long size = 0;
            var files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                var fileInfo = new FileInfo(file);
                size += fileInfo.Length;
            }

            return size;
        }

        public static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        #endregion
    }
}
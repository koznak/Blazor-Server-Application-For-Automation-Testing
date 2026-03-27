namespace TestingApp.Services
{
    public class FileHandlingService
    {
        public async Task<string> SimulateFileUploadAsync(string fileName, long fileSize)
        {
            // Simulate file upload with progress
            await Task.Delay(1000);
            return $"File '{fileName}' ({FormatFileSize(fileSize)}) uploaded successfully";
        }

        public string FormatFileSize(long bytes)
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

        public bool IsValidFileType(string fileName, string[] allowedExtensions)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return allowedExtensions.Contains(ext);
        }
    }
}

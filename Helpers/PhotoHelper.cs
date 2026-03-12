namespace StudentManagement.Helpers
{
    public static class PhotoHelper
    {
        private const long MaxFileSize = 2 * 1024 * 1024; // 2MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };

        public static async Task<string?> SavePhotoAsync(IFormFile? photo, IWebHostEnvironment env)
        {
            if (photo == null || photo.Length == 0)
                return null;

            if (photo.Length > MaxFileSize)
                throw new InvalidOperationException("File size must be less than 2MB.");

            var extension = Path.GetExtension(photo.FileName).ToLower();
            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException("Only .jpg, .jpeg, .png and .gif files are allowed.");

            var uploadsFolder = Path.Combine(env.WebRootPath, "uploads", "students");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await photo.CopyToAsync(stream);

            return $"/uploads/students/{fileName}";
        }

        public static void DeletePhoto(string? photoPath, IWebHostEnvironment env)
        {
            if (string.IsNullOrEmpty(photoPath)) return;

            var fullPath = Path.Combine(env.WebRootPath, photoPath.TrimStart('/'));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}

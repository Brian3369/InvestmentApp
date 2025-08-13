namespace ItlaInvestmentApp.Helpers
{
    public static class FileManage
    {
        public static string? UploadFile(IFormFile? file, int id, string folderName, bool isEditMode = false, string? imagePathh = "")
        {
            if (isEditMode && file == null)
            {
                return imagePathh;
            }

            if (file == null)
            {
                return string.Empty;
            }

            string basePath = $"/Images/{folderName}/{id}";
            string path = Path.Combine(Directory.GetCurrentDirectory(), $"wwwroot/{basePath}");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            Guid guid = Guid.NewGuid();
            FileInfo fileInfo = new(file.FileName);
            string fileName = guid + fileInfo.Extension;

            string fullFilePath = Path.Combine(path, fileName);

            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            if (isEditMode)
            {
                string[] oldImagaPath = imagePathh.Split('/');
                string oldFileName = oldImagaPath[^1]; // Get the last part of the path which is the file name
                string completeoldpath = Path.Combine(path, oldFileName);

                if (File.Exists(completeoldpath))
                {
                    File.Delete(completeoldpath);
                }
            }

            return $"{basePath}/{fileName}";
        }
        public static bool DeleteFile(int id, string folderName)
        {
            string basePath = $"/Images/{folderName}/{id}";
            string path = Path.Combine(Directory.GetCurrentDirectory(), $"wwwroot/{basePath}");

            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
            else
            {
                return false;
            }
            return true;
        }
    }
}

namespace ECommerce.PL.Helpers
{
    public class DocumentSettings
    {

            public static async Task<string> UploadFileAsync(IFormFile file, string folderName)
            {
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", folderName);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

                string filePath = Path.Combine(folderPath, fileName);

                using var fileStream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(fileStream);

                return $"/images/{folderName}/{fileName}";
            }
       
    }
}

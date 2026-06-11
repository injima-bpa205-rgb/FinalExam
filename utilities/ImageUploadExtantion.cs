namespace FinalExam.utilities
{
    public static class ImageUploadExtantion
    {
            public static string UploadImage(this IFormFile file, IWebHostEnvironment env)
            {
                string fileName = Guid.NewGuid() + file.FileName;
                string path = Path.Combine(env.WebRootPath, "assets", "img", fileName);
                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                return fileName;
        }
    }
}

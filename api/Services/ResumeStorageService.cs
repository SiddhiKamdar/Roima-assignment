using Microsoft.AspNetCore.Http;

namespace api.Services
{
    public class ResumeStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public ResumeStorageService(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
        }

        /// Saves the uploaded resume to App_Data/Resumes and returns the relative path.
        public async Task<string> SaveResumeAsync(IFormFile file)
        {
            var rootRelative = _config["ResumeStorage:RootPath"] ?? "App_Data/Resumes";
            var rootPhysical = Path.Combine(_env.ContentRootPath, rootRelative);

            if (!Directory.Exists(rootPhysical))
            {
                Directory.CreateDirectory(rootPhysical);
            }

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(rootPhysical, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // store relative path, e.g. App_Data/Resumes/xxxx.pdf
            return Path.Combine(rootRelative, fileName).Replace("\\", "/");
        }

        /// Gets the physical path for a stored resume relative path.
        public string GetPhysicalPath(string relativePath)
        {
            return Path.Combine(_env.ContentRootPath, relativePath);
        }
    }
}

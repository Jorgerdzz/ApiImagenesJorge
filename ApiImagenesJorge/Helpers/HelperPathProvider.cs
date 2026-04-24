namespace ApiImagenesJorge.Helpers
{
    public enum Folders { Images }
    public class HelperPathProvider
    {
        private IWebHostEnvironment hostEnvironment;
        private IHttpContextAccessor contextAccessor;

        public HelperPathProvider(IWebHostEnvironment hostEnvironment, IHttpContextAccessor contextAccessor)
        {
            this.hostEnvironment = hostEnvironment;
            this.contextAccessor = contextAccessor;
        }

        public string MapPath(string fileName, Folders folder)
        {
            string carpeta = "";
            if (folder == Folders.Images)
            {
                carpeta = "images";
            }

            string rootPath = this.hostEnvironment.WebRootPath;
            string path = Path.Combine(rootPath, carpeta, fileName);
            return path;
        }

        public string MapUrlPath(string fileName, Folders folder)
        {
            string carpeta = "";
            if (folder == Folders.Images)
            {
                carpeta = "images";
            }

            var request = this.contextAccessor.HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";

            string urlPath = $"{baseUrl}/{carpeta}/{fileName}";
            return urlPath;
        }
    }
}

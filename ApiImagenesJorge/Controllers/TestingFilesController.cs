using ApiImagenesJorge.Helpers;
using ApiImagenesJorge.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiImagenesJorge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestingFilesController : ControllerBase
    {
        private HelperPathProvider helper;

        public TestingFilesController(HelperPathProvider helper)
        {
            this.helper = helper;
        }

        [HttpPost]
        public async Task<ActionResult<FileResponse>> UploadImage([FromBody] FileModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.FileContent))
            {
                return BadRequest(new { mensaje = "No se ha recibido ninguna imagen" });
            }

            // 1. Obtener la ruta física (donde se guarda) usando tu Helper
            string pathFisico = this.helper.MapPath(model.FileName, Folders.Images);

            // 2. Limpiar el string base64 si es necesario
            // A veces Angular envía el base64 con una cabecera tipo "data:image/jpeg;base64,..."
            // C# no entiende esa cabecera, solo necesita los datos crudos.
            string base64Data = model.FileContent;
            if (base64Data.Contains(","))
            {
                base64Data = base64Data.Split(',')[1];
            }

            // 3. Convertir el Base64 a un array de Bytes
            byte[] imageBytes = Convert.FromBase64String(base64Data);

            // 4. Guardar el archivo físicamente en wwwroot/images
            await System.IO.File.WriteAllBytesAsync(pathFisico, imageBytes);

            // 5. Generar la URL pública usando tu Helper
            string urlPublica = this.helper.MapUrlPath(model.FileName, Folders.Images);

            // Devolvemos el objeto con el nombre y la URL
            return Ok(new FileResponse
            {
                FileName = model.FileName,
                UrlPath = urlPublica
            });
        }

        [HttpGet("[action]")]
        public ActionResult<List<FileResponse>> Images()
        {
            // Usamos el helper para llegar a la carpeta (pasando string vacio)
            string pathCarpeta = Path.GetDirectoryName(this.helper.MapPath("dummy.txt", Folders.Images));

            // Si la carpeta no existe, devolvemos una lista vacía
            if (!Directory.Exists(pathCarpeta))
            {
                return Ok(new List<FileResponse>());
            }

            // Leemos los nombres de los archivos
            string[] files = Directory.GetFiles(pathCarpeta);

            // Convertimos cada archivo en nuestro modelo FileResponse con su URL
            var response = files.Select(f => new FileResponse
            {
                FileName = Path.GetFileName(f),
                UrlPath = this.helper.MapUrlPath(Path.GetFileName(f), Folders.Images)
            }).ToList();

            return Ok(response);
        }

    }
}

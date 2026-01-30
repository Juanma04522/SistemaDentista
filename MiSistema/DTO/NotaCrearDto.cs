using Microsoft.AspNetCore.Http;

namespace MiSistema.DTO
{
    public class NotaCrearDto
    {
        public int ClienteId { get; set; }
        public string? Procedimiento { get; set; }
        public string? Observaciones { get; set; }
        public List<IFormFile> Fotos { get; set; }
    }
}

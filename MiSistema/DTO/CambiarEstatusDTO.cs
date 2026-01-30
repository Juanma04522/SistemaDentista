using MiSistema.Models;

namespace MiSistema.DTO
{
    public class CambiarEstatusDTO
    {
        public int CitaId { get; set; }
        public EstatusCita NuevoEstatus { get; set; }
    }
}

namespace MiSistema.DTO
{
    public class PaginacionRespuesta<T>
    {
        public List<T> Items { get; set; }
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
        public int TotalRegistros { get; set; }
        public bool TienePaginaSiguiente => PaginaActual < TotalPaginas;
        public bool TienePaginaAnterior => PaginaActual > 1;
    }
}

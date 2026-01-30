using Microsoft.AspNetCore.Hosting;
using Microsoft.Identity.Client;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Services
{
    public class NotaClinicaServicio
    {
        private readonly INotaClinica _notaClinicaRepositorio;
        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly IWebHostEnvironment _env;

        public NotaClinicaServicio(INotaClinica notaClinicaRepositorio, IClienteRepositorio clienteRepositorio, IWebHostEnvironment env)
        {
            _notaClinicaRepositorio = notaClinicaRepositorio;
            _clienteRepositorio = clienteRepositorio;
            _env = env;
        }

        public async Task<List<NotaClinica>> ListarNotas()
        {
            return await _notaClinicaRepositorio.ListarNotasClinicas();
        }

        public async Task<List<NotaClinica>> ObtenerPorClienteId(int clienteId)
        {
            return await _notaClinicaRepositorio.ObtenerPorClienteId(clienteId);
        }

        public async Task<NotaClinica> ObtenerPorID(int id) 
        {
            return await _notaClinicaRepositorio.ObtenerPorId(id);
        }

        public async Task<NotaClinica> CrearNota(NotaClinica nota, List<IFormFile> archivosFotos)
        {
            var cliente = await _clienteRepositorio.ObtenerPorId(nota.ClienteId);
            if (cliente == null)
                throw new Exception("Cliente no encontrado");

            if(archivosFotos != null && archivosFotos.Count > 0)
            {
                nota.Fotos = new List<FotoNota>();

                foreach(var archivo in archivosFotos)
                {
                    string urlImagen = await GuardarImagenEnServidor(archivo);

                    nota.Fotos.Add(new FotoNota
                    {
                        UrlFoto = urlImagen,
                        FechaSubida = DateTime.Now
                    });
                }
            }

            nota.FechaCreacion = DateTime.Now;
            return await _notaClinicaRepositorio.CrearNotaClinica(nota);
        }

        public async Task<NotaClinica> ActualizarNota(int id, string nuevaObservacion, List<IFormFile> nuevasFotos)
        {
            var notaExistente = await _notaClinicaRepositorio.ObtenerPorId(id);
            if (notaExistente == null)
                throw new Exception("Notaclínica no encontrada");

            notaExistente.Observaciones = nuevaObservacion;

            if (nuevasFotos != null && nuevasFotos.Count > 0)
            {
                if (notaExistente.Fotos == null)
                    notaExistente.Fotos = new List<FotoNota>();

                foreach (var archivo in nuevasFotos)
                {
                    string urlImagen = await GuardarImagenEnServidor(archivo);
                    notaExistente.Fotos.Add(new FotoNota
                    {
                        UrlFoto = urlImagen,
                        FechaSubida = DateTime.Now
                    });
                }
            }

            return await _notaClinicaRepositorio.ActualizarNotaClinica(notaExistente);

        }

        public async Task<bool> EliminarNota(int id)
        {
            var nota = await _notaClinicaRepositorio.ObtenerPorId(id);
            if (nota == null)
                throw new Exception("Nota no encontrada");

            if(nota.Fotos != null)
            {
                foreach(var fotos in nota.Fotos)
                {
                    BorrarImagenDelServidor(fotos.UrlFoto);
                }
            }

            return await _notaClinicaRepositorio.EliminarNotaClinica(id);
        }

        private async Task<string> GuardarImagenEnServidor(IFormFile archivo)
        {
            // 1. Intentamos obtener la ruta oficial
            string rutaRaiz = _env.WebRootPath;

            // 2. SALVAVIDAS: Si viene vacía (porque no existe la carpeta wwwroot),
            // la construimos manualmente usando el directorio actual.
            if (string.IsNullOrWhiteSpace(rutaRaiz))
            {
                rutaRaiz = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            // 3. Ahora sí, combinamos con seguridad
            string carpetaDestino = Path.Combine(rutaRaiz, "imagenes_notas");

            // 4. Crear la carpeta si no existe
            if (!Directory.Exists(carpetaDestino))
                Directory.CreateDirectory(carpetaDestino);

            string extension = Path.GetExtension(archivo.FileName);
            string nombreArchivo = $"{Guid.NewGuid()}{extension}";

            string rutaCompleta = Path.Combine(carpetaDestino, nombreArchivo);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            return $"/imagenes_notas/{nombreArchivo}";
        }

        private void BorrarImagenDelServidor(string urlRelativa)
        {
            try
            {
                string rutaRelativaSinBarra = urlRelativa.TrimStart('/');
                string rutaCompleta = Path.Combine(_env.WebRootPath, rutaRelativaSinBarra);

                if (File.Exists(rutaCompleta))
                    File.Delete(rutaCompleta);
                
            }
            catch
            {
               
            }
        }

    }
}
